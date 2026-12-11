"""Офлайн-проверки зафиксированного ответа и обработки дефектов."""
import copy
import hashlib
import json
import math
import pathlib
import unittest

from probe import summarize

ROOT = pathlib.Path(__file__).parent / "evidence"


class ProbeTests(unittest.TestCase):
    def setUp(self):
        self.payload = json.loads((ROOT / "measurement/response.json").read_bytes())

    def test_manifest_complete_and_valid(self):
        manifest = json.loads((ROOT / "manifest.json").read_text())
        actual = {p.relative_to(ROOT).as_posix() for p in ROOT.rglob("*")
                  if p.is_file() and p.name != "manifest.json"}
        self.assertEqual(set(manifest), actual)
        for name, digest in manifest.items():
            self.assertEqual(hashlib.sha256((ROOT / name).read_bytes()).hexdigest(), digest, name)

    def test_source_register(self):
        records = json.loads((ROOT / "source-register.json").read_text())
        self.assertEqual(len(records), 10)
        self.assertEqual(len({r["original_path"] for r in records}), 10)
        for record in records:
            self.assertFalse((ROOT / record["original_path"]).exists())
            self.assertTrue(record["url"].startswith("https://"))
            self.assertIn("2026-12-11", record["retrieved"])
            self.assertRegex(record["original_sha256"], r"^[0-9a-f]{64}$")
            self.assertTrue((ROOT / record["summary_path"]).is_file())

    def test_raw_identity_and_attribution(self):
        self.assertEqual(hashlib.sha256((ROOT / "measurement/response.json").read_bytes()).hexdigest(),
                         "a32ec6ceb48eb97fc313f0e3f75336d867d727201efeee0886f3f85ea41b2441")
        readme = (ROOT.parent / "README.md").read_text()
        for required in ("Weather data by Open-Meteo.com", "ECMWF IFS HRES", "https://creativecommons.org/licenses/by/4.0/"):
            self.assertIn(required, readme)

    def test_checksum(self):
        meta = json.loads((ROOT / "measurement/metadata.json").read_text())
        self.assertEqual(meta["sha256"], hashlib.sha256((ROOT / "measurement/response.json").read_bytes()).hexdigest())
        self.assertEqual(meta["http_status"], "200")

    def test_ten_future_days_and_daily_coverage(self):
        meta = json.loads((ROOT / "measurement/metadata.json").read_text())
        from datetime import datetime, timezone, timedelta
        fetched = datetime.fromisoformat(meta["finished_at_utc"])
        for result in summarize(self.payload):
            self.assertEqual(result["samples"], 264)
            self.assertEqual(result["daily_samples"], 11)
            last = datetime.fromisoformat(result["last"]).replace(tzinfo=timezone.utc)
            self.assertGreaterEqual(last - fetched, timedelta(days=10))

    def test_missing_is_not_zero_and_units(self):
        for p in self.payload:
            self.assertTrue(all(v is None for v in p["hourly"]["freezing_level_height"]))
            self.assertEqual(p["hourly_units"]["freezing_level_height"], "undefined")
            self.assertEqual(p["hourly_units"]["snowfall"], "cm")
            self.assertEqual(p["hourly_units"]["snow_depth"], "m")
            self.assertTrue(any(v == 0 for v in p["hourly"]["snowfall"]))

    def test_values(self):
        for p in self.payload:
            for name, values in p["hourly"].items():
                if name in ("time", "freezing_level_height"):
                    continue
                self.assertTrue(all(isinstance(v, (int, float)) and math.isfinite(v) for v in values))
                if name != "temperature_2m":
                    self.assertTrue(all(v >= 0 for v in values))
                if name == "wind_direction_10m":
                    self.assertTrue(all(v <= 360 for v in values))

    def test_reject_truncated_array(self):
        bad = copy.deepcopy(self.payload)
        bad[0]["hourly"]["snowfall"].pop()
        with self.assertRaises(ValueError):
            summarize(bad)

    def test_reject_missing_hour(self):
        bad = copy.deepcopy(self.payload)
        bad[0]["hourly"]["time"][1] = bad[0]["hourly"]["time"][0]
        with self.assertRaises(ValueError):
            summarize(bad)

    def test_daily_sums_match_hourly(self):
        for p in self.payload:
            for hourly, daily in [("snowfall", "snowfall_sum"), ("precipitation", "precipitation_sum")]:
                for day, value in enumerate(p["daily"][daily]):
                    self.assertAlmostEqual(sum(p["hourly"][hourly][day*24:(day+1)*24]), value, delta=0.11)


if __name__ == "__main__":
    unittest.main()
