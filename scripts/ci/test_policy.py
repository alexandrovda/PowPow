"""Offline regression guard; deliberately accepts only the reviewed workflow."""
import json
from pathlib import Path
import re
import os
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]


class SafetyPolicy(unittest.TestCase):
    def test_workflow_structure(self):
        # JSON is a YAML subset, so no third-party parser is needed in CI.
        workflow = json.loads((ROOT / '.github/workflows/docker-ci.yml').read_text())
        self.assertEqual(set(workflow), {'name', 'on', 'permissions', 'jobs'})
        self.assertEqual(workflow['on'], {
            'pull_request': {'branches': ['master']},
            'push': {'branches': ['master']}, 'workflow_dispatch': {}})
        self.assertEqual(workflow['permissions'], {'contents': 'read'})
        self.assertEqual(set(workflow['jobs']), {'verify'})
        job = workflow['jobs']['verify']
        self.assertEqual(set(job), {'runs-on', 'timeout-minutes', 'steps'})
        self.assertEqual(job['runs-on'], 'ubuntu-24.04')
        self.assertEqual(job['steps'], [
            {'uses': 'actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683',
             'with': {'persist-credentials': False}},
            {'name': 'Validate CI safety policy',
             'run': "python3 -m unittest discover -s scripts/ci -p 'test_*.py' -v"},
            {'name': 'Scan source and dependencies, build, test and scan images',
             'run': 'bash scripts/ci/verify.sh'}])

    def test_negative_paths(self):
        # Same unprivileged steps for internal PR, fork PR, master push and manual run.
        workflow = json.loads((ROOT / '.github/workflows/docker-ci.yml').read_text())
        for event in ('pull_request', 'fork_pull_request', 'push', 'workflow_dispatch'):
            with self.subTest(event=event):
                content = json.dumps(workflow) + (ROOT / 'scripts/ci/verify.sh').read_text()
                for forbidden in ('${{ secrets.', 'login-action', 'docker login', 'docker push',
                                  'pull_request_target', 'id-token', 'packages:', ':latest',
                                  'workflow_run', 'environment:', '/var/run/docker.sock'):
                    self.assertNotIn(forbidden, content)

    def test_image_pins_and_scans(self):
        script = (ROOT / 'scripts/ci/verify.sh').read_text()
        self.assertEqual(len(re.findall(r'@sha256:[0-9a-f]{64}', script)), 2)
        self.assertIn('--scanners vuln,secret', script)
        self.assertIn('--severity HIGH,CRITICAL --exit-code 1', script)
        self.assertIn('dotnet test UnitTests/UnitTests.csproj', script)
        self.assertNotIn('dotnet test PowPow.sln', script)
        for app in ('PowAlertTelegramBot', 'WeatherForecastFetcher'):
            text = (ROOT / app / 'Dockerfile').read_text()
            self.assertEqual(len(re.findall(r'FROM .*@sha256:[0-9a-f]{64}', text)), 2)
            self.assertNotIn('apt-get upgrade', text)

    def test_context_boundary(self):
        lines = (ROOT / '.dockerignore').read_text().splitlines()
        self.assertIn('**', lines)
        self.assertNotIn('!.git', lines)
        for pattern in ('**/secrets*.json', '**/.env*', '**/*.key', '**/bin', '**/obj'):
            self.assertIn(pattern, lines)
        self.assertFalse(any(line.startswith('!') for line in lines[lines.index('**/bin'):]))


class CommandBoundary(unittest.TestCase):
    def run_verification(self, fail_scan=False):
        with tempfile.TemporaryDirectory(dir=ROOT) as folder:
            work = Path(folder)
            docker = work / 'docker'
            docker.write_text(r"""#!/usr/bin/env python3
import json, os, sys
with open(os.environ['COMMAND_LOG'], 'a') as log:
    log.write(json.dumps(sys.argv[1:]) + '\n')
if os.environ.get('FAIL_SCAN') == '1' and 'fs' in sys.argv:
    sys.exit(7)
""")
            docker.chmod(0o755)
            log = work / 'commands.jsonl'
            result = subprocess.run(['bash', str(ROOT / 'scripts/ci/verify.sh')],
                cwd=work, env={**os.environ, 'PATH': str(work) + ':' + os.environ['PATH'],
                'COMMAND_LOG': str(log), 'FAIL_SCAN': '1' if fail_scan else '0'},
                capture_output=True, text=True)
            commands = [json.loads(line) for line in log.read_text().splitlines()]
            return result, commands

    def test_commands_never_publish(self):
        result, commands = self.run_verification()
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(sum(args[0] == 'build' for args in commands), 2)
        self.assertEqual(sum('image' in args and '--input' in args for args in commands), 2)
        for args in commands:
            self.assertNotIn(args[0], ('login', 'push'))
            self.assertNotIn('--push', args)
        self.assertEqual(sum(any('dotnet test UnitTests/' in arg for arg in args)
                             for args in commands), 1)

    def test_scanner_failure_stops_build(self):
        result, commands = self.run_verification(fail_scan=True)
        self.assertEqual(result.returncode, 7, result.stderr)
        self.assertEqual(len(commands), 1)


if __name__ == '__main__':
    unittest.main()
