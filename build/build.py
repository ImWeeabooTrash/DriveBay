"""Builds DriveBay.exe: one file that has the whole app in it (engine, page and Python) and starts it with a double-click.

BUILD.cmd, next to this folder, does everything by itself: it gets Python and starts this script with it. By hand:

  python build/build.py [--python <a ready Python folder>] [--out <folder>]

What it uses: the C# compiler that is part of Windows, the official embeddable Python, and four packages from PyPI
(parts.json, each checked against its SHA-256). With --python nothing is downloaded: that folder must be an embeddable Python
that already has the packages. GNU GPL v3."""
import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

NAME, LABEL, HOME = 'DriveBay', 'Beta 1', 'github.com/ImWeeabooTrash/DriveBay'
HERE = Path(__file__).resolve().parent
ROOT, WORK = HERE.parent, HERE / 'work'
PAPERS = ['README.md', 'LICENSE', 'NOTICE', 'CREDITS.md']
NEED = ['app/engine/main.py', 'app/engine/garagedrive.py', 'app/ui/index.html', 'app/ui/app.js'] + PAPERS
WIN = Path(os.environ.get('WINDIR', r'C:\Windows'))
CSC = WIN / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
# what must never end up in a shared file: keys, tokens, saves
SECRET = re.compile(r'relay\.token|(^|/)config\.json$|(^|/)keys\.json$|\.sav$|SARC\d{4}|memory\.dat$|\.pfx$|\.pem$', re.I)


def stop(why):
    raise SystemExit('\nSTOPPED: %s' % why)


def fetch(part, cache):
    """A part from its official address, or from the cache; only ever used when its SHA-256 is the one in parts.json."""
    f = cache / part['url'].rsplit('/', 1)[1]
    if not f.is_file():
        print('  getting', f.name)
        r = subprocess.run([str(WIN / 'System32/curl.exe'), '-sSfL', '--retry', '3', '-o', str(f), part['url']], capture_output=True)     # Windows' own
        if r.returncode:
            f.unlink(missing_ok=True)
            stop('%s could not be downloaded (%s). Check the internet connection and start again.' % (f.name, r.stderr.decode('utf-8', 'replace').strip()))
    if hashlib.sha256(f.read_bytes()).hexdigest() != part['sha256']:
        f.unlink()
        stop('%s is not the file it should be, so it was deleted. Start again.' % f.name)
    return f


def runtime(to, cache):
    """The embeddable Python with the packages, laid out the way Save Garage's own Windows version has it."""
    parts = json.loads((HERE / 'parts.json').read_text('utf-8'))
    cache.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(fetch(parts['python'], cache)) as z:
        z.extractall(to)
    with open(next(to.glob('python3*._pth')), 'ab') as f:
        f.write(b'Lib\\site-packages\r\n')
    site = to / 'Lib' / 'site-packages'
    site.mkdir(parents=True)
    for p in parts['packages']:
        with zipfile.ZipFile(fetch(p, cache)) as z:
            z.extractall(site)


def main():
    a = argparse.ArgumentParser()
    a.add_argument('--python', type=Path)
    a.add_argument('--out', type=Path, default=ROOT / 'dist')
    a = a.parse_args()
    if os.name != 'nt' or not CSC.is_file():
        stop('this needs 64-bit Windows 10 or 11 (its C# compiler was not found).')
    missing = [f for f in NEED if not (ROOT / f).is_file()]
    if missing:
        stop('files are missing: %s. Unzip or download the whole folder again.' % ', '.join(missing))

    print('1 of 3: putting the app together')
    stage = WORK / 'stage'
    if stage.exists():
        shutil.rmtree(stage)
    quiet = shutil.ignore_patterns('__pycache__', '*.pyc', '.git*')
    shutil.copytree(ROOT / 'app', stage, ignore=quiet)
    for f in PAPERS:
        shutil.copy2(ROOT / f, stage / f)
    if a.python:
        shutil.copytree(a.python, stage / 'python', ignore=quiet)
    else:
        runtime(stage / 'python', WORK / 'cache')
    # how this file was made goes along with it
    (stage / 'source/build/logo').mkdir(parents=True)
    shutil.copy2(ROOT / 'BUILD.cmd', stage / 'source')
    for f in sorted(p for p in list(HERE.glob('*.*')) + list((HERE / 'logo').glob('*.*')) if p.is_file()):
        shutil.copy2(f, stage / 'source/build' / f.relative_to(HERE))
    files = sorted(p for p in stage.rglob('*') if p.is_file())
    bad = [n for n in (p.relative_to(stage).as_posix() for p in files) if SECRET.search(n)]
    if bad:
        stop('these must not be in a shared file: %s' % bad)

    print('2 of 3: packing %d files' % len(files))
    pack = WORK / 'app.zip'
    with zipfile.ZipFile(pack, 'w', zipfile.ZIP_DEFLATED) as z:
        for p in files:
            i = zipfile.ZipInfo(p.relative_to(stage).as_posix(), (2026, 1, 1, 0, 0, 0))
            i.compress_type = zipfile.ZIP_DEFLATED
            z.writestr(i, p.read_bytes(), compresslevel=9)

    print('3 of 3: making %s.exe' % NAME)
    base = re.search(r"^VERSION = '([0-9.]+)'", (stage / 'engine/app.py').read_text('utf-8'), re.M).group(1)
    values = {'Name': NAME, 'Folder': NAME, 'Home': HOME, 'Label': LABEL, 'Base': base, 'Id': hashlib.sha256(pack.read_bytes()).hexdigest()[:16],
              'FileVersion': '%s.%s' % (base, re.sub(r'\D', '', LABEL) or '0')}
    (WORK / 'Build.cs').write_text('internal static class Build\n{\n%s}\n' % ''.join('    public const string %s = "%s";\n' % kv for kv in values.items()), 'utf-8')
    a.out.mkdir(parents=True, exist_ok=True)
    exe = a.out / (NAME + '.exe')
    r = subprocess.run([str(CSC), '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/warn:4', '/codepage:65001', '/out:' + str(exe),
                        '/win32icon:' + str(HERE / 'logo/icon.ico'), '/win32manifest:' + str(HERE / 'app.manifest'), '/resource:%s,app.zip' % pack]
                       + ['/reference:' + d for d in ('System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll', 'System.IO.Compression.dll')]
                       + [str(HERE / 'Starter.cs'), str(WORK / 'Build.cs')], capture_output=True)
    said = (r.stdout + r.stderr).decode('utf-8', 'replace').strip()
    if said:
        print(said)
    if r.returncode:
        stop('Windows could not make the file. If %s is open right now, close it and start again.' % NAME)
    data = exe.read_bytes()
    digest = hashlib.sha256(data).hexdigest()
    (a.out / 'SHA256SUMS.txt').write_text('%s  %s\n' % (digest, exe.name), 'ascii', newline='\n')
    print('\n%s %s, made from Save Garage %s\n%s\n%.1f MB, SHA-256 %s' % (NAME, LABEL, base, exe, len(data) / 1e6, digest))


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8', errors='replace')
    main()
