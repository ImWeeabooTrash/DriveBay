"""Tries a finished DriveBay.exe the way a new user would, on its own, with a made-up save (selftest-save.bin, nothing in it is
from a real save): the first start, the page, a car set to all-wheel drive, saving, reading the file back, a second
double-click, closing, and putting files back that went missing. The app goes into a throwaway folder with a difficult name.

  python build/selftest.py dist/DriveBay.exe [folder to use]"""
import json
import os
import shutil
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request
from pathlib import Path

HERE = Path(__file__).resolve().parent
OPEN = urllib.request.build_opener(urllib.request.ProxyHandler({}))
SLOT, RALLY = 'SARC0004', '5b653ef6'                # the save's name for the app; the rally Sugoi's set, half and half
sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding='utf-8', errors='replace')


def check(ok, what):
    print('  %s  %s' % ('ok    ' if ok else 'FAILED', what), flush=True)
    if not ok:
        raise SystemExit(1)


class App:
    def __init__(self, exe, home):
        self.exe, self.home, self.p, self.url = str(exe), Path(home), None, None

    def start(self):
        """Seconds until it answers."""
        note = self.home / 'data' / 'address.txt'
        note.unlink(missing_ok=True)
        t = time.monotonic()
        self.p = subprocess.Popen([self.exe, '--folder', str(self.home), '--no-browser'])
        while time.monotonic() - t < 180:
            if self.p.poll() is not None:
                raise SystemExit('it closed itself: %s' % self.p.poll())
            try:
                self.url = note.read_text('utf-8').strip().rstrip('/')
                self.get('/api/state')
                return time.monotonic() - t
            except (OSError, ValueError):
                time.sleep(0.2)
        log = self.home / 'data' / 'starter.log'
        raise SystemExit('it did not start in 3 minutes\n' + (log.read_text('utf-8', 'replace')[-3000:] if log.is_file() else ''))

    def read(self, path):
        with OPEN.open(self.url + path, timeout=60) as r:
            return r.read()

    def get(self, path):
        return json.loads(self.read(path))

    def post(self, path, body, kind='application/json'):
        q = urllib.request.Request(self.url + path, data=body, method='POST', headers={'Content-Type': kind, 'Origin': self.url})
        try:
            with OPEN.open(q, timeout=120) as r:
                return json.loads(r.read())
        except urllib.error.HTTPError as e:
            raise SystemExit('%s: %s %s' % (path, e.code, e.read()[:600]))

    def answers(self):
        try:
            self.get('/api/state')
            return True
        except (OSError, ValueError):
            return False

    def close(self):
        """Closes the window like a click on its X."""
        subprocess.run(['taskkill', '/PID', str(self.p.pid)], capture_output=True)
        try:
            return self.p.wait(40)
        except subprocess.TimeoutExpired:
            return None


def main():
    exe = Path(sys.argv[1]).resolve()
    home = Path(sys.argv[2]).resolve() if len(sys.argv) > 2 else Path(tempfile.gettempdir()) / 'DriveBay Jürgen Müller 测试 & co'
    if home.exists():
        shutil.rmtree(home)
    a = App(exe, home)
    print('Trying %s' % exe)
    s = a.start()
    check(True, 'first start, ready after %.1f seconds' % s)
    page = a.read('/').decode('utf-8')
    check('Modified version of Save Garage, not the official one' in page and 'Based on Save Garage by NotHGM' in page, 'the page opens and says what it is')

    save = (HERE / 'selftest-save.bin').read_bytes()
    a.post('/api/local-open?name=' + SLOT, save, 'application/octet-stream')
    state = a.get('/api/state')
    slot = state['slots'][0]
    cars = {v['label']: v for v in a.get('/api/garage?file=' + slot['file'])['vehicles']}
    check(sorted(cars) == ['Bison 1800', 'Dominator', 'Sugoi'] and cars['Sugoi']['driveEdit'], 'a save opens and its cars can be set')
    a.post('/api/patch', json.dumps({'slot': slot['file'], 'selectionId': state.get('selectionId'), 'revision': slot.get('revision'),
                                     'garage': {'experimental': True, 'drives': [{'key': cars['Sugoi']['key'], 'set': RALLY}]}}).encode())
    job = {}
    for _ in range(300):
        job = a.get('/api/state')['job']
        if job['status'] != 'running':
            break
        time.sleep(0.2)
    check(job['status'] == 'done', 'the Sugoi set to all-wheel drive is saved')

    sys.path.insert(0, str(home / 'app' / 'engine'))
    import garage
    made = [p for p in (home / 'data').rglob(SLOT) if p.parent.name == 'edited']
    check(len(made) == 1, 'the edited save is a file of its own')
    before, after = ({v['label']: v['driveSet'] for v in garage.read(b)['vehicles']} for b in (save, made[0].read_bytes()))
    check(after['Sugoi'] == RALLY and before['Sugoi'] != RALLY and all(after[k] == before[k] for k in before if k != 'Sugoi'),
          'read back: the Sugoi drives all four wheels, the other cars are as they were')

    again = subprocess.run([str(exe), '--folder', str(home), '--no-browser'], timeout=60).returncode
    check(again == 0 and a.answers(), 'a second double-click only shows the one that runs')
    check(a.close() == 0 and not a.answers(), 'closing the window ends everything')

    for gone in ('app/engine/garagedrive.py', 'app/ui/app.js'):
        (home / gone).unlink()
    s = a.start()
    check(all((home / f).is_file() for f in ('app/engine/garagedrive.py', 'app/ui/app.js')), 'missing files put back by itself, ready after %.1f seconds' % s)
    check(made[0].is_file(), 'the edited save is still there')
    check(a.close() == 0, 'closed')
    for _ in range(20):
        shutil.rmtree(home, ignore_errors=True)
        if not home.exists():
            break
        time.sleep(0.5)
    print('Everything works.')


if __name__ == '__main__':
    main()
