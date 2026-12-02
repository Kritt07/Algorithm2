"""Compact, independently checked inputs for the printed report."""
import json
import math
import os
import verify as v

summary=json.loads((v.OUT/'summary.json').read_text(encoding='utf-8'))
v.results.extend(summary['results'])
for case in range(10):
    a=[1+case,2+case,3+case]
    v.run(2,'3\n'+' '.join(map(str,a)),v.brokers(a),f'Отчёт: набор {case+1}')
    a=[1+case,2,1,3]; k=1+case%4
    v.run(6,'4\n'+' '.join(map(str,a))+f'\n{k}',v.novel(a,k),f'Отчёт: набор {case+1}')
    a=[case]*10; value=4294967295 if case==9 else case+10
    v.run(7,'10 3\n'+' '.join(map(str,a))+f'\n1 0 9\n2 0 {value}\n1 0 0',f'{sum(a)}\n{value}',f'Отчёт: набор {case+1}')
    s=['a','aa','aaa','abab','abc','abcab','aaba','banana','aaaaab','abacaba'][case]
    f=v.substrings(s)
    v.run(12,s,max(len(k)*count for k,count in f.items()),f'Отчёт: набор {case+1}')
    v.run(29,s,len(f),f'Отчёт: набор {case+1}')
    nums=[case+1,(case+2)**2,(case+2)**2+1,100+case,121+case]
    v.run(15,'5\n'+' '.join(map(str,nums)),'\n'.join(str(i+1) for i,x in enumerate(nums) if math.isqrt(x)**2==x),f'Отчёт: набор {case+1}')
    v.run(18,f'5\nput {case} {case+10}\nget {case}\ndelete {case}\nget {case}\ndelete {case}',f'{case+10}\n{case+10}\nNone\nNone',f'Отчёт: набор {case+1}')
    s=['a','a','ab','ab','aa','abc','aba','aab','abab','abcab'][case]
    t=['aa','bb','aab','abab','aaaa','abcbc','ababa','aaab','ababab','abcabcab'][case]
    v.run(19,f'{len(s)} {len(t)}\n{s}\n{t}',v.pumping(s,t),f'Отчёт: набор {case+1}')
    a=['2[a]b','3[a]'] if case%2 else [f'{case//2+1}[ab]','ababa']
    v.run(22,'2\n'+'\n'.join(a),os.path.commonprefix([v.decode(x) for x in a]),f'Отчёт: набор {case+1}')
    s=['a','zz','aba','ababa','abc','aabbcc','banana','tebidohtebidoh','zzzza','abcabc'][case]
    f=v.substrings(s); best=max(f.values())
    v.run(24,s,lambda x: x in f and f[x]==best,f'Отчёт: набор {case+1}')
summary['results']=v.results
(v.OUT/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
print('100 compact report cases PASS')
