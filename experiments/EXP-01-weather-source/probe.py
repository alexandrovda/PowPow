"""Один публичный batch-запрос; без credentials, повторов и production-данных."""
import argparse
import datetime as dt
import hashlib
import json
import pathlib
import subprocess
import urllib.parse

POINTS = [
    {"name": "Шамони", "latitude": 45.9237, "longitude": 6.8694},
    {"name": "Эльбрус", "latitude": 43.35, "longitude": 42.45},
    {"name": "Японские Альпы", "latitude": 36.16, "longitude": 137.67},
]
PARAMS = {
    "latitude": ",".join(str(p["latitude"]) for p in POINTS),
    "longitude": ",".join(str(p["longitude"]) for p in POINTS),
    "models": "ecmwf_ifs",
    "hourly": "temperature_2m,precipitation,snowfall,snow_depth,wind_speed_10m,wind_gusts_10m,wind_direction_10m,freezing_level_height",
    "daily": "temperature_2m_max,temperature_2m_min,precipitation_sum,snowfall_sum",
    "forecast_days": 11, "timezone": "GMT", "wind_speed_unit": "ms",
}
URL = "https://api.open-meteo.com/v1/forecast?" + urllib.parse.urlencode(PARAMS)


def summarize(payload):
    results = []
    if not isinstance(payload, list) or len(payload) != len(POINTS):
        raise ValueError("Ожидался batch из трёх точек")
    for point, data in zip(POINTS, payload):
        hourly = data["hourly"]
        times = [dt.datetime.fromisoformat(t) for t in hourly["time"]]
        if not times or any(b - a != dt.timedelta(hours=1) for a, b in zip(times, times[1:])):
            raise ValueError("Пустая/нерегулярная временная ось")
        if any(len(values) != len(times) for values in hourly.values()):
            raise ValueError("Неравные длины массивов")
        results.append({
            "requested": point,
            "returned": {k: data[k] for k in ("latitude", "longitude", "elevation")},
            "first": times[0].isoformat(), "last": times[-1].isoformat(),
            "samples": len(times), "axis_hours": len(times),
            "nulls": {k: sum(v is None for v in values) for k, values in hourly.items() if k != "time"},
            "hourly_units": data["hourly_units"], "daily_units": data["daily_units"],
            "daily_samples": len(data["daily"]["time"]),
        })
    return results


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--collect", type=pathlib.Path, help="Новый каталог; выполняет один HTTP-запрос")
    parser.add_argument("--fixture", type=pathlib.Path, default=pathlib.Path(__file__).parent / "evidence/measurement/response.json")
    args = parser.parse_args()
    fixture = args.fixture
    if args.collect:
        args.collect.mkdir(parents=True, exist_ok=False)
        fixture = args.collect / "response.json"
        started = dt.datetime.now(dt.timezone.utc).isoformat()
        result = subprocess.run(["curl", "--silent", "--show-error", "--max-time", "30",
                                 "--dump-header", str(args.collect / "headers.txt"),
                                 "--output", str(fixture), "--write-out", "%{http_code}", URL],
                                capture_output=True, text=True, check=True)
        headers = args.collect / "headers.txt"
        headers.write_text(headers.read_text().rstrip() + "\n")
        metadata = {"url": URL, "source": "Open-Meteo", "model_requested": "ecmwf_ifs",
                    "points": POINTS, "started_at_utc": started,
                    "finished_at_utc": dt.datetime.now(dt.timezone.utc).isoformat(),
                    "http_status": result.stdout, "bytes": fixture.stat().st_size,
                    "sha256": hashlib.sha256(fixture.read_bytes()).hexdigest()}
        (args.collect / "metadata.json").write_text(json.dumps(metadata, ensure_ascii=False, indent=2) + "\n")
        if result.stdout != "200":
            raise RuntimeError("HTTP " + result.stdout)
    summary = summarize(json.loads(fixture.read_bytes()))
    print(json.dumps(summary, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
