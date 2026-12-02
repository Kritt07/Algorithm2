"""Independent reference checks; Python libraries are used only by the test harness."""
import collections
import ctypes
import heapq
import itertools
import json
import math
import os
from pathlib import Path
import random
import re
import subprocess
import time

ROOT = Path(__file__).resolve().parents[1]
DLL = ROOT / 'HomeWork2/bin/Release/net10.0/HomeWork2.dll'
OUT = ROOT / 'tests/results'
OUT.mkdir(parents=True, exist_ok=True)
RNG = random.Random(20261202)
results = []


def run(task, data, expected, label, save=True):
    begin = time.perf_counter()
    process = subprocess.Popen(['dotnet', str(DLL), str(task)], stdin=subprocess.PIPE,
                               stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    actual, error = process.communicate(data.encode('ascii'), timeout=120)
    elapsed = (time.perf_counter() - begin) * 1000
    peak = None
    if os.name == 'nt':
        class Counters(ctypes.Structure):
            _fields_ = [('cb', ctypes.c_ulong), ('faults', ctypes.c_ulong)] + [
                (name, ctypes.c_size_t) for name in ['peak', 'working', 'pp', 'p', 'pnp', 'np', 'page', 'peakpage']]
        counters = Counters(); counters.cb = ctypes.sizeof(counters)
        if ctypes.windll.psapi.GetProcessMemoryInfo(ctypes.c_void_p(int(process._handle)), ctypes.byref(counters), counters.cb):
            peak = counters.peak / 1024 / 1024
    actual = actual.decode('ascii').strip()
    ok = expected(actual) if callable(expected) else actual == str(expected).strip()
    assert process.returncode == 0 and ok, (task, label, data[:500], actual[:500], expected, error)
    if save:
        index = 1 + sum(r['task'] == task for r in results)
        stem = f'{task:02d}-{index:02d}'
        (OUT / (stem + '.in')).write_text(data, encoding='ascii')
        (OUT / (stem + '.out')).write_text(actual + '\n', encoding='ascii')
        results.append(dict(task=task, index=index, label=label, input=stem+'.in', output=stem+'.out',
                            ms=round(elapsed, 2), peak_mb=round(peak, 2) if peak else None, ok=ok))


def brokers(a):
    a = a.copy(); heapq.heapify(a); total = 0
    while len(a) > 1:
        value = heapq.heappop(a) + heapq.heappop(a); total += value; heapq.heappush(a, value)
    return f'{total // 100}.{total % 100:02d}'


def novel(a, k):
    # Independent dynamic programming over all last-volume boundaries.
    prefix = [0]
    for v in a: prefix.append(prefix[-1] + v)
    dp = [0] + [10**9] * len(a)
    for _ in range(k):
        dp = [10**9] + [min(max(dp[j], prefix[i] - prefix[j]) for j in range(i)) for i in range(1, len(a)+1)]
    return dp[-1]


def substrings(s):
    return collections.Counter(s[i:j] for i in range(len(s)) for j in range(i+1, len(s)+1))


def pumping(s, t):
    difference = len(t) - len(s)
    return sum(s[:i] + s[i:j] * (1 + difference // (j-i)) + s[j:] == t
               for i in range(len(s)) for j in range(i+1, len(s)+1) if difference % (j-i) == 0)


def decode(s):
    while '[' in s:
        s = re.sub(r'([1-9])\[([a-z]*)\]', lambda m: m[2] * int(m[1]), s)
    return s


def main():
    # All published examples, with a semantic checker for non-unique answers.
    readme = (ROOT / 'README.md').read_text(encoding='utf-8-sig')
    samples = 0
    for section in re.split(r'^## ', readme, flags=re.M)[1:]:
        match = re.match(r'(\d+)\.', section)
        if not match: continue
        task = int(match[1]); blocks = re.findall(r'```text\s*\n(.*?)```', section, re.S)
        for i in range(0, len(blocks), 2):
            expected = blocks[i+1]
            if task == 24:
                text = blocks[i].strip(); freq = substrings(text); maximum = max(freq.values())
                expected = lambda a: a in freq and freq[a] == maximum
            run(task, blocks[i], expected, f'Пример {i//2+1} из README'); samples += 1

    for task in [2, 6, 7, 12, 15, 18, 19, 22, 24, 29]:
        for case in range(10):
            if task == 2:
                a = [[1,1], [10**6,10**6], [1]*17, list(range(20,0,-1))][case] if case < 4 else [RNG.randint(1,10**6) for _ in range(25)]
                run(task, str(len(a))+'\n'+'\n'.join(map(str,a)), brokers(a), f'Набор {case+1}: куча и повторы')
            elif task == 6:
                a = [32767] if case == 0 else [RNG.randint(1,100) for _ in range(1+case)]
                k = 1 if case < 2 else len(a) if case == 2 else RNG.randint(1,len(a))
                run(task, f'{len(a)}\n'+ ' '.join(map(str,a))+f'\n{k}', novel(a,k), f'Набор {case+1}: K={k}')
            elif task == 7:
                a = [RNG.randrange(2**32) for _ in range(10+case)]; original = a.copy(); commands=[]; answers=[]
                for j in range(100):
                    if j % 3:
                        left = RNG.randrange(len(a)); right = RNG.randrange(left,len(a))
                        commands.append(f'1 {left} {right}'); answers.append(str(sum(a[left:right+1])))
                    else:
                        index=RNG.randrange(len(a)); value=0 if j%2 else 2**32-1
                        commands.append(f'2 {index} {value}'); a[index]=value
                run(task,f'{len(a)} 100\n'+'\n'.join(map(str,original))+'\n'+'\n'.join(commands),'\n'.join(answers), f'Набор {case+1}: присваивания и суммы')
            elif task in [12,29]:
                s = ['a','aa','abababab','abcdefghijklmnopqrstuvwxyz'][case] if case < 4 else ''.join(RNG.choices('abc',k=30))
                freq=substrings(s); answer=max(len(k)*v for k,v in freq.items()) if task==12 else len(freq)
                run(task,s,answer,f'Набор {case+1}: перекрытия и различные символы')
            elif task == 15:
                numbers=[1,2,4,10**98,(10**50-1)**2,10**100-1]
                for j in range(80):
                    root=RNG.randrange(1,10**RNG.randint(1,50)); numbers.append(root*root + (j%3-1))
                numbers=[max(1,v) for v in numbers]
                expected='\n'.join(str(i+1) for i,v in enumerate(numbers) if math.isqrt(v)**2==v)
                run(task,str(len(numbers))+'\n'+'\n'.join(map(str,numbers)),expected,f'Набор {case+1}: квадраты и соседи до 100 цифр')
            elif task == 18:
                table={}; commands=[]; expected=[]
                for j in range(200):
                    key=RNG.choice([0,10**9,RNG.randrange(20)]); op=RNG.choice(['put','get','delete'])
                    if op=='put':
                        value=RNG.randrange(10**9+1); table[key]=value; commands.append(f'put {key} {value}')
                    else:
                        commands.append(f'{op} {key}'); expected.append(str(table.get(key,'None')))
                        if op=='delete': table.pop(key,None)
                run(task,'200\n'+'\n'.join(commands),'\n'.join(expected),f'Набор {case+1}: обновление и удаление')
            elif task == 19:
                s=''.join(RNG.choices('ab',k=1+case)); i=RNG.randrange(len(s)); j=RNG.randrange(i+1,len(s)+1)
                t=s[:i]+s[i:j]*RNG.randint(2,5)+s[j:]
                if case%3==0: t=t[:-1]+'c'
                run(task,f'{len(s)} {len(t)}\n{s}\n{t}',pumping(s,t),f'Набор {case+1}: период и несовпадения')
            elif task == 22:
                packed=[['a'],['a','b'],['9[a]','a'],['1[1[1[a]]]','a'],['2[ab]c','ababc'],['2[3[a]b]','3[a]ba'],['a','ab'],['9[9[ab]]','ababac'],['abc','abc','abc'],['z2[ab]','z2[ac]']][case]
                decoded=[decode(s) for s in packed]; common=os.path.commonprefix(decoded)
                run(task,str(len(packed))+'\n'+'\n'.join(packed),common,f'Набор {case+1}: вложенность и общий префикс')
            else:
                s=['a','z'*50,'abcdefghijklmnopqrstuvwxyz'][case] if case < 3 else ''.join(RNG.choices('abc',k=50))
                freq=substrings(s); maximum=max(freq.values())
                run(task,s,lambda a: a in freq and freq[a]==maximum,f'Набор {case+1}: допустимый оптимум')
        print(f'Task {task}: examples and 10 reference cases PASS', flush=True)

    # Additional random oracle checks of the less immediate string algorithms.
    for case in range(120):
        s=''.join(RNG.choices('abc',k=RNG.randint(1,18)))
        i=RNG.randrange(len(s)); j=RNG.randrange(i+1,len(s)+1)
        t=s[:i]+s[i:j]*RNG.randint(2,6)+s[j:]
        if case%2: t=''.join(RNG.choices('abc',k=len(t)))
        run(19,f'{len(s)} {len(t)}\n{s}\n{t}',pumping(s,t),'Random oracle',False)
        freq=substrings(s)
        run(12,s,max(len(k)*v for k,v in freq.items()),'Random oracle',False)
        run(29,s,len(freq),'Random oracle',False)
    print('360 additional random string checks PASS',flush=True)

    # Boundary inputs. These files are retained in full, without huge inline tables.
    n=10**6
    a=[10**6]*n
    depth=(n-1).bit_length(); cost=(n*depth-(2**depth-n))*10**6
    run(2,f'{n}\n'+('1000000\n'*n),f'{cost//100}.{cost%100:02d}','Граница N=1000000, Ci=1000000')
    a=[327]*99+[394]
    for k in [1,100]: run(6,'100\n'+' '.join(map(str,a))+f'\n{k}',sum(a) if k==1 else max(a),f'Граница N=100, сумма=32767, K={k}')
    n=500000
    run(7,f'{n} {n}\n'+('4294967295\n'*n)+('1 0 499999\n'*n),('\n'.join([str(n*(2**32-1))]*n)),'Граница N=M=500000, значения 2^32-1')
    n=100001
    run(12,'a'*n,((n+1)*(n+1))//4,'100001 одинаковый символ; верхняя граница в условии отсутствует')
    run(15,'1000000\n'+('9'*100+'\n')*1000000,'','Граница N=1000000, 100 цифр, неквадраты')
    # Deliberately expensive exact checks, so performance limitations are visible.
    value=str((10**50-1)**2)
    run(15,'1000000\n'+(value+'\n')*1000000,'\n'.join(map(str,range(1,1000001))),'Граница N=1000000, 100 цифр, все квадраты')
    commands=[]; expected=[]
    for cycle in range(5):
        for i in range(100000): commands.append(f'put {cycle*100000+i} {i}')
        for i in range(100000): commands.append(f'delete {cycle*100000+i}'); expected.append(str(i))
    run(18,'1000000\n'+'\n'.join(commands),'\n'.join(expected),'Граница: миллион команд, 100000 живых ключей, повторное использование узлов')
    n=5000000; d=5000000
    expected=sum(n-p+1 for p in range(1,n+1) if d%p==0)
    run(19,f'{n} {n+d}\n'+'a'*n+'\n'+'a'*(n+d),expected,'Граница m=10000000; периодическая строка')
    run(19,'9999999 10000000\n'+'a'*9999999+'\n'+'a'*10000000,9999999,'Граница n=9999999, m=10000000')
    run(22,'1000\n'+('a'*100000+'\n')*1000,'a'*100000,'Граница: 1000 строк по 100000 символов')
    run(22,'1\n'+'1['*100000+'a'+']'*100000,'a','Глубина вложенности 100000 без рекурсии')
    run(29,'a'*5000,5000,'Граница: длина 5000')
    # Native file interface of task 6.
    folder=OUT/'file-mode'; folder.mkdir(exist_ok=True)
    (folder/'INPUT.TXT').write_text('3\n1 2 1\n2',encoding='ascii')
    subprocess.run(['dotnet',str(DLL),'6','--files'],cwd=folder,check=True)
    assert (folder/'OUTPUT.TXT').read_text().strip()=='3'
    (OUT/'summary.json').write_text(json.dumps(dict(samples=samples,random_checks=360,results=results),ensure_ascii=False,indent=2),encoding='utf-8')
    print(f'PASS: {samples} published examples, {len(results)} retained cases, 360 random checks, file mode',flush=True)


if __name__ == '__main__': main()
