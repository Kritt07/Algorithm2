$ErrorActionPreference = 'Stop'
$reportRoot = Split-Path -Parent $PSScriptRoot
$reportPath = (Get-ChildItem -LiteralPath (Join-Path $reportRoot 'delivery') -Filter '*.docx').FullName
$renderFolder = Join-Path $reportRoot 'tmp\report-render'
New-Item -ItemType Directory -Force -Path $renderFolder | Out-Null
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
    $document = $word.Documents.Open($reportPath)
    $document.Repaginate()
    foreach ($toc in $document.TablesOfContents) { $toc.Update() }
    $document.Fields.Update() | Out-Null
    $document.Repaginate()
    foreach ($toc in $document.TablesOfContents) { $toc.UpdatePageNumbers() }
    $document.Save()
    $document.ExportAsFixedFormat((Join-Path $renderFolder 'report.pdf'), 17)
    Write-Output "Pages: $($document.ComputeStatistics(2))"
    $document.Close(0)
} finally { $word.Quit() }
