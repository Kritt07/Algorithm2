"""Create standalone C# submission files from the tested shared implementation."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
out=ROOT/'delivery/solutions'; out.mkdir(parents=True,exist_ok=True)
for task in [2,6,7,12,15,18,19,22,24,29]:
    files=['FastIO.cs',f'Task{task:02d}.cs']
    if task in [12,29]: files.append('SuffixArray.cs')
    content='using System;\nusing System.IO;\n\n'
    for name in files:
        text=(ROOT/'HomeWork2'/name).read_text(encoding='utf-8-sig')
        content+='\n'.join(line for line in text.splitlines() if not line.startswith('using ') and not line.startswith('namespace '))+'\n\n'
    source='File.OpenRead("INPUT.TXT")' if task==6 else 'Console.OpenStandardInput()'
    target='File.Create("OUTPUT.TXT")' if task==6 else 'Console.OpenStandardOutput()'
    content+=f'''internal static class Program
{{
    private static void Main()
    {{
        using Stream source = {source};
        using Stream target = {target};
        var input = new FastInput(source);
        var output = new FastOutput(target);
        Task{task:02d}.Solve(input, output);
        output.Flush();
    }}
}}
'''
    (out/f'Task{task:02d}.cs').write_text(content,encoding='utf-8')
(out/'Standalone.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <TaskNumber Condition="'$(TaskNumber)' == ''">02</TaskNumber>
  </PropertyGroup>
  <ItemGroup><Compile Include="Task$(TaskNumber).cs" /></ItemGroup>
</Project>
''',encoding='utf-8')
print('10 standalone solutions exported')
