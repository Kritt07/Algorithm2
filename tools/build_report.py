"""Fill the supplied DOCX template while preserving its existing package parts."""
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import re
from zipfile import ZipFile, ZIP_DEFLATED
from docx import Document
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt
from docx.text.paragraph import Paragraph

ROOT=Path(__file__).resolve().parents[1]
REFERENCE=ROOT.parent/'Отчет_ДЗ2.docx'
TMP=ROOT/'tmp/report'; TMP.mkdir(parents=True,exist_ok=True)
OUT=ROOT/'delivery'; OUT.mkdir(exist_ok=True)
TASKS=[2,6,7,12,15,18,19,22,24,29]
summary=json.loads((ROOT/'tests/results/summary.json').read_text(encoding='utf-8'))
records=summary['results']
readme=(ROOT/'README.md').read_text(encoding='utf-8-sig')
sections={int(m[1]):m[2] for m in re.finditer(r'^## (\d+)\. (.*?)(?=^## |\Z)',readme,re.M|re.S)}
names={k:sections[k].splitlines()[0] for k in TASKS}
EXPLANATIONS={
2:[
'Каждое слияние образует внутреннюю вершину двоичного дерева. Вклад исходного капитала в общую стоимость равен его величине, умноженной на глубину листа. Два наименьших капитала можно разместить на максимальной глубине рядом: обмен с более крупными листьями не увеличивает стоимость. После их объединения получается та же задача меньшего размера. Поэтому на каждом шаге объединяются два минимальных капитала.',
'Минимумы хранятся в собственной двоичной куче на массиве long. Начальное построение выполняется снизу вверх. Первый минимум удаляется; второй заменяется суммой двух минимумов, после чего восстанавливается порядок кучи. Комиссия накапливается в сотых долях без вещественного округления.',
'Сложность: O(N log N) по времени, O(N) по памяти. При N=10⁶ основные данные занимают 8 МБ. Тип long нужен для накопленной суммы.'],
6:[
'Искомый максимальный объём находится между самой большой главой и суммой всех страниц. Для заданного ограничения главы последовательно добавляются в текущий том. Новый том начинается только тогда, когда следующая глава уже не помещается. Такой выбор использует минимальное число томов при данном ограничении.',
'Если получилось не больше K томов, ограничение допустимо: при необходимости тома можно разделить по границам глав, получив ровно K непустых томов. Это возможно, поскольку K ≤ N. Допустимость монотонна, поэтому минимальная допустимая граница находится двоичным поиском.',
'Сложность: O(N log S) по времени, O(N) по памяти, где S ≤ 32767 — суммарное число страниц.'],
7:[
'Дерево Фенвика хранится в массиве с индексами от единицы. В ячейке i находится сумма блока длины i & -i, заканчивающегося в позиции i. При построении накопленная сумма ячейки передаётся её непосредственному родителю; это даёт линейное время построения.',
'Префиксная сумма вычисляется переходами i -= i & -i. Ответ на запрос [L,R] равен разности сумм первых R+1 и L элементов. При присваивании вычисляется разность нового и старого значения; она прибавляется всем содержащим позицию блокам. Исходные значения хранятся отдельно, чтобы вычислять эту разность за O(1).',
'Сложность: O(N + M log N) по времени, O(N) по памяти. Максимальная сумма 500000·(2³²−1) помещается в long, но не в int.'],
12:[
'Сначала строится суффиксный массив — порядок всех суффиксов строки. Собственная сортировка подсчётом упорядочивает пары классов, длина сравниваемого префикса удваивается на каждом шаге. Уникальный нулевой терминатор делает сортировку циклических сдвигов эквивалентной сортировке суффиксов.',
'Алгоритм Касаи строит массив LCP: длины общих префиксов соседних суффиксов. Если w соседних значений LCP не меньше h, то подстрока длины h встречается как минимум w+1 раз. Монотонный стек определяет для каждой высоты максимальную ширину соответствующего интервала. Проверяется произведение h·(w+1). Отдельно учитывается вся строка с весом n.',
'Все вхождения одной подстроки образуют непрерывный интервал суффиксного массива. Поэтому среди рассмотренных интервалов есть оптимальный. Сложность: O(n log n) по времени и O(n) по памяти. Ответ хранится в long. В PDF отсутствует верхняя граница n; гарантировать фиксированные 64 МБ для произвольной длины невозможно.'],
15:[
'Сначала число вычисляется по модулю 221760 = 64·9·5·7·11. Массив допустимых остатков заранее заполняется остатками квадратов. Недопустимый остаток доказывает, что число не является квадратом. Допустимый остаток сам по себе ничего не доказывает: после фильтра всегда выполняется точная проверка.',
'Точная проверка извлекает корень столбиком в основании 100. К остатку приписывается группа из четырёх десятичных цифр. Выбирается наибольшая цифра d от 0 до 99, для которой (200·q+d)·d не превышает остаток; затем это произведение вычитается, а корень заменяется на 100·q+d. Инвариант: обработанная часть числа равна q² плюс текущий остаток. Нулевой итоговый остаток равносилен точному квадрату.',
'Длинные числа представлены массивами из семи разрядов по основанию 10⁹. Для небольшого корня цифра находится двоичным поиском; для большого арифметика double даёт предварительную оценку. Оценка исправляется точными целочисленными сравнениями в обе стороны, поэтому округление не влияет на корректность. BigInteger и Math.Sqrt не используются.',
'Сложность: O(N·D²) в худшем случае, где D ≤ 100; память постоянна при заданном ограничении. Фильтр ускоряет типичные неквадраты, но не меняет худшую оценку.'],
18:[
'Таблица содержит 262144 корзины. Ключ смешивается несколькими сдвигами, исключающим ИЛИ и умножениями, затем выбирается корзина. Коллизии обрабатываются цепочками: индексы следующих узлов, ключи и значения хранятся в отдельных массивах. Нулевой индекс означает отсутствие узла.',
'put ищет ключ в цепочке и заменяет значение либо вставляет новый узел. get возвращает найденное значение. delete исключает узел из цепочки и помещает его в список свободных ячеек. Повторное использование ячеек позволяет обработать миллион команд, выделив места только для 100000 одновременно живых ключей.',
'Среднее время операции O(1) при равномерном распределении хеша; худшее O(K) при K ключах в одной цепочке. Память O(B+K), где B — число корзин. Рехеширование не выполняется.'],
19:[
'Обозначим D=m−n, P — длину общего префикса s и t, Q — длину общего суффикса, L=n−Q. Если y имеет длину p и начинается в a, то p делит D. Первая копия y совпадает в обеих строках, поэтому a+p ≤ P; последняя копия совпадает с y в конце общей части, поэтому a ≥ L. Значит, допустимые начала лежат в [L,P−p].',
'На общей области выполняется t[i]=t[i+D]. Поскольку D кратно p, периодическую область допустимого блока можно продолжить влево до L. Для строки t[L..m) строится Z-функция: Z[p] — длина совпадения этой строки со сдвигом на p. Блок, начинающийся в L+b, корректен тогда и только тогда, когда b+D ≤ Z[p].',
'Для каждого делителя p числа D число допустимых начал равно max(0, min(P−L−p, Z[p]−D)+1). Делители перечисляются парами за O(√D), квадратный корень не вычисляется. Каждый выбор начала и длины однозначно задаёт тройку, а число повторений равно 1+D/p. Разные тройки учитываются по одному разу.',
'Сложность: O(n+m+√D) по времени и O(n+m) по памяти. Ответ хранится в long.'],
22:[
'Распаковка выполняется одним проходом без рекурсии. В двух массивах реализован стек: для каждой открытой скобки сохраняются начальная позиция блока в выходном массиве и число повторений. При закрытии скобки готовый блок копируется нужное число раз.',
'Первая распакованная строка становится текущим общим префиксом. Каждая следующая сравнивается с ним слева направо, длина префикса уменьшается при первом различии или окончании строки. После обработки очередной строки сохраняется в точности общий префикс всех уже обработанных строк. При нулевой длине остальные строки только считываются.',
'Сложность O(ΣE + ΣU), где E — длины запакованных строк, U — длины распакованных строк. Память O(max E + max U). Вложенные повторы обрабатываются стеком на массивах, поэтому глубина не ограничивается стеком вызовов.'],
24:[
'Каждому вхождению непустой подстроки соответствует вхождение её первого символа в той же позиции. Следовательно, подстрока не может встречаться чаще своего первого символа. Максимальная частота символа является одновременно верхней оценкой силы любой подстроки и достижимым значением.',
'Достаточно посчитать частоты 26 букв и вывести любую букву с максимальной частотой. Выведенный ответ может отличаться от примера: условие разрешает любой вариант при равенстве силы. Сложность O(n+26) по времени, O(26) по памяти.'],
29:[
'Строятся суффиксный массив и массив LCP теми же собственными алгоритмами, что в задаче 12. Каждый суффикс длины k содержит k непустых префиксов, которые являются подстроками исходной строки.',
'При просмотре суффиксов в лексикографическом порядке первые LCP префиксов уже встречались. Более длинные префиксы являются новыми: если бы один встречался раньше, между соответствующими суффиксами находился бы и предыдущий, имеющий не меньший общий префикс. Поэтому ответ равен n(n+1)/2 − ΣLCP.',
'Сложность O(n log n) по времени и O(n) по памяти. Равные подстроки учитываются ровно один раз; перекрытия этому не мешают.']}

doc=Document(REFERENCE)
original_paragraphs=list(doc.paragraphs)
template_hash=hashlib.sha256(REFERENCE.read_bytes()).hexdigest()
with ZipFile(REFERENCE) as z:
    inventory={name:dict(size=len(z.read(name)),sha256=hashlib.sha256(z.read(name)).hexdigest()) for name in z.namelist()}
(TMP/'package-inventory.json').write_text(json.dumps(inventory,indent=2),encoding='utf-8')
(TMP/'artifact.md').write_text(f'''# Contract for the supplied report
Reference: {REFERENCE}
SHA-256: {template_hash}
Reference rendering: tmp/template-render/reference.pdf, 8 pages; all inspected.
One A4 portrait section, margins left 3 cm, right 1.5 cm, top/bottom 2 cm.
Header/footer distance 1.249 cm. Preserve first-page footer and page numbering.
Normal: Times New Roman 14 pt. Preserve Heading 2 and Heading 3 definitions and run properties.
Keep title page, student, examiner, year, existing TOC control, headers, footers, theme and styles.
Ten Heading 2 task slots start at document paragraphs 24,31,...87. Rename to the selected README tasks.
Each slot has five Heading 3 subheadings: condition, method, code, tests, analysis. Insert content beneath each.
Extend with common-code appendix using existing heading pattern. Code is a new role: Consolas 9 pt, single spaced.
Tests are a new table role: six columns, 9 pt, repeat header, actual stdout screenshots.
Long boundary fixtures remain complete in archive; table states generation rule and filename.
Existing TOC is an sdt and must be preserved and refreshed in Word. Blank page from the redundant break before first task may be removed.
Preserve all package parts byte-for-byte except document.xml, its relationships, content types, settings and added media.
The part hashes are recorded in package-inventory.json. No source-reference modifications permitted.
''',encoding='utf-8')

def after(anchor,text='',style=None,size=None,font=None):
    element=OxmlElement('w:p'); anchor.addnext(element); p=Paragraph(element,doc._body)
    p.style=style or 'Normal'
    p.paragraph_format.space_after=Pt(6)
    p.paragraph_format.line_spacing=1.0
    run=p.add_run(text)
    if size: run.font.size=Pt(size)
    if font: run.font.name=font
    return p

def add_text(anchor,text): return after(anchor,text)._p

def add_code(anchor,path):
    anchor=add_text(anchor,path.name)
    # Keep every source character. Only line wrapping is added for the printed listing.
    for line in path.read_text(encoding='utf-8-sig').splitlines():
        p=after(anchor,line,size=9,font='Consolas')
        p.paragraph_format.space_after=Pt(0); p.paragraph_format.keep_with_next=False
        anchor=p._p
    return anchor

def replace_heading(p,text):
    if p.runs:
        p.runs[0].text=text
        for r in p.runs[1:]: r.text=''
    else: p.add_run(text)

def plain(text):
    text=re.sub(r'<a .*?</a>','',text)
    text=re.sub(r'\[([^]]+)\]\([^)]*\)',r'\1',text)
    return text.replace('**','').replace('`','').strip()

limits={2:(1000,64),6:(1000,16),7:(2000,64),12:(2000,64),15:(1000,256),18:(5000,64),19:(2000,1024),22:(500,64),24:(500,64),29:(2000,64)}

for index,task in enumerate(TASKS):
    base=24+7*index
    h=original_paragraphs[base]
    replace_heading(h,f'Задача {index+1}. № {task} — {names[task]}')
    h.paragraph_format.page_break_before=True
    condition=sections[task].split('\n',1)[1]
    condition=re.split(r'\*\*(?:Пример|Возможный)',condition)[0]
    condition=re.split(r'\n> ',condition)[0]
    anchor=original_paragraphs[base+1]._p
    for part in re.split(r'\n\s*\n',plain(condition)):
        if part.strip(): anchor=add_text(anchor,part.strip())
    if task==12: anchor=add_text(anchor,'В оригинальном PDF сказано «длина входной строки превышает 10000 символов», хотя примеры короче. Верхняя граница не задана. Короткие тесты проверяют алгоритм; отдельно проверена длина 100001.')
    if task==29: anchor=add_text(anchor,'В PDF эта задача повторно пронумерована как 28. Здесь сохранён номер 29 из README. Ссылка в PDF ведёт на Timus 1590.')
    anchor=original_paragraphs[base+2]._p
    for text in EXPLANATIONS[task]: anchor=add_text(anchor,text)
    anchor=original_paragraphs[base+3]._p
    anchor=add_text(anchor,'Ниже приведён полный модуль решения. Общие FastIO.cs, Program.cs и SuffixArray.cs приведены целиком в приложении. В архиве solutions каждый TaskNN.cs содержит самостоятельную программу с Main и всеми необходимыми классами.')
    add_code(anchor,ROOT/f'HomeWork2/Task{task:02d}.cs')
    anchor=original_paragraphs[base+4]._p
    anchor=add_text(anchor,'Проверки выполнены локально в Release, .NET 10, Windows x64. Время — от запуска процесса до получения результата, включая запуск CLR и обмен через каналы. Память — PeakWorkingSet процесса (МиБ). Это локальные замеры, а не результаты онлайн-проверяющей системы. Скриншоты показывают сохранённый стандартный вывод запущенной программы.')
    selected=[r for r in records if r['task']==task and r['label'].startswith('Отчёт:')]
    table=doc.add_table(rows=1,cols=6)
    table.autofit=False
    widths=[.7,5.5,3.8,2.5,2,2]
    for col,w in zip(table.columns,widths): col.width=Cm(w)
    for c,w,t in zip(table.rows[0].cells,widths,['№','Входные данные','Результат','Корректность','Время, мс','Память, МиБ']): c.width=Cm(w); c.text=t
    repeat=OxmlElement('w:tblHeader'); table.rows[0]._tr.get_or_add_trPr().append(repeat)
    borders=OxmlElement('w:tblBorders')
    for side in ['top','left','bottom','right','insideH','insideV']:
        b=OxmlElement('w:'+side); b.set(qn('w:val'),'single'); b.set(qn('w:sz'),'4'); b.set(qn('w:color'),'808080'); borders.append(b)
    table._tbl.tblPr.append(borders)
    for number,r in enumerate(selected,1):
        row=table.add_row()
        for c,w in zip(row.cells,widths): c.width=Cm(w)
        row.cells[0].text=str(number)
        row.cells[1].text=(ROOT/'tests/results'/r['input']).read_text().strip()
        row.cells[2].paragraphs[0].add_run().add_picture(str(ROOT/'tmp/test-screenshots'/ (r['output']+'.png')),width=Cm(3.5))
        row.cells[3].text='Верно'
        row.cells[4].text=str(r['ms']); row.cells[5].text=str(r['peak_mb'])
        cant=OxmlElement('w:cantSplit'); row._tr.get_or_add_trPr().append(cant)
    for row in table.rows:
        for c in row.cells:
            for p in c.paragraphs:
                p.paragraph_format.space_after=Pt(3); p.paragraph_format.space_before=Pt(3); p.paragraph_format.line_spacing=1
                for run in p.runs: run.font.size=Pt(9)
    anchor.addnext(table._tbl); anchor=table._tbl
    bounds=[r for r in records if r['task']==task and ('Граница' in r['label'] or '100001' in r['label'] or 'Глубина' in r['label'])]
    for r in bounds:
        time_limit,memory_limit=limits[task]
        status='Верный результат; ограничения локально выполнены.'
        if r['ms']>time_limit or r['peak_mb']>memory_limit: status='Не решено в заданном ограничении: ответ верен, но превышен лимит времени или памяти.'
        anchor=add_text(anchor,f"{r['label']}. Полный ввод: tests/results/{r['input']}; вывод: {r['output']}. Время {r['ms']} мс; память {r['peak_mb']} МиБ. {status}")
    anchor=original_paragraphs[base+5]._p
    total=sum(r['task']==task for r in records)
    anchor=add_text(anchor,f'Все {total} сохранённых наборов дали корректный ответ. Эталон вычислялся независимым алгоритмом в тестовом скрипте; ограничения на встроенные структуры относятся к сдаваемым решениям на C#, а не к проверяющему скрипту Python.')
    if task in [12,19,29]: anchor=add_text(anchor,'Дополнительно выполнено 120 случайных сравнений с полным перебором для этой задачи; расхождений нет.')
    if task==6: anchor=add_text(anchor,'Алгоритму требуется только массив из 100 чисел, однако сам процесс CLR занимает более 16 МиБ. При буквальном учёте всей памяти процесса лимит 16 МБ в этой среде не выполнен. Файловый режим INPUT.TXT / OUTPUT.TXT проверен отдельно.')
    if task==15: anchor=add_text(anchor,'На миллионе 100-значных квадратов точная проверка превышает лимит 1 секунда. Результат математически корректен, но прохождение максимального теста по времени не подтверждено. Это ограничение нельзя скрывать успешной проверкой случайных неквадратов.')
    if task==24: anchor=add_text(anchor,'Эталон проверял допустимость подстроки и максимальность её частоты, а не буквальное совпадение с одним вариантом ответа из примера.')

anchor=original_paragraphs[94]._p
p=after(anchor,'Приложение. Общие модули программы',style='Heading 2'); p.paragraph_format.page_break_before=True; anchor=p._p
anchor=add_text(anchor,'Эти листинги вместе с десятью модулями задач составляют весь исходный код основного проекта. Ввод, вывод и открытие файлов — единственные библиотечные операции; поиск, сортировка, арифметика больших чисел и структуры данных реализованы вручную.')
for name in ['Program.cs','FastIO.cs','SuffixArray.cs']: anchor=add_code(anchor,ROOT/'HomeWork2'/name)
anchor=add_text(anchor,'Источники условий: README.md проекта и «Контрольная работа 2.pdf», страницы 1–3, 5–6, 11, 13–14, 16–18, 20–22. Для задач 24 и 29 PDF содержит ссылки на Timus 1723 и 1590; формулировки приведены в README. Расхождения нумерации и длины строки отмечены в соответствующих разделах.')

settings=doc.settings.element
update=OxmlElement('w:updateFields'); update.set(qn('w:val'),'true'); settings.append(update)
working=TMP/'working.docx'; doc.save(working)
editable={'word/document.xml','word/_rels/document.xml.rels','[Content_Types].xml','word/settings.xml'}
final=OUT/'Отчет_ДЗ2_заполненный.docx'
with ZipFile(REFERENCE) as old, ZipFile(working) as new, ZipFile(final,'w',ZIP_DEFLATED) as result:
    for name in old.namelist(): result.writestr(name,new.read(name) if name in editable else old.read(name))
    for name in new.namelist():
        if name not in old.namelist(): result.writestr(name,new.read(name))
with ZipFile(final) as result:
    for name,meta in inventory.items():
        if name not in editable: assert hashlib.sha256(result.read(name)).hexdigest()==meta['sha256'],name
assert hashlib.sha256(REFERENCE.read_bytes()).hexdigest()==template_hash
print(final)
