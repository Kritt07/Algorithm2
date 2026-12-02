"""Compile each submission independently and compare it with a saved run."""
from pathlib import Path
import subprocess
import json

root=Path(__file__).resolve().parents[1]
folder=root/'delivery/solutions'
records=json.loads((root/'tests/results/summary.json').read_text(encoding='utf-8'))['results']
for task in [2,6,7,12,15,18,19,22,24,29]:
    build=subprocess.run(['dotnet','build',str(folder/'Standalone.csproj'),'-c','Release',f'-p:TaskNumber={task:02d}'],capture_output=True)
    assert build.returncode==0,build.stdout.decode(errors='replace')
    record=next(r for r in records if r['task']==task and r['label'].startswith('Отчёт:'))
    data=(root/'tests/results'/record['input']).read_bytes()
    expected=(root/'tests/results'/record['output']).read_bytes().strip()
    cwd=root/'tmp/standalone-check'; cwd.mkdir(parents=True,exist_ok=True)
    if task==6: (cwd/'INPUT.TXT').write_bytes(data)
    result=subprocess.run(['dotnet',str(folder/'bin/Release/net10.0/Standalone.dll')],input=data,capture_output=True,cwd=cwd,check=True)
    actual=(cwd/'OUTPUT.TXT').read_bytes() if task==6 else result.stdout
    assert actual.replace(b'\r\n',b'\n').strip()==expected.replace(b'\r\n',b'\n'),(task,actual,expected)
    print(f'Standalone {task:02d}: build and execution PASS',flush=True)
