// Screenshots of actual saved stdout from the independent test harness.
const fs = require('fs');
const path = require('path');
const { pathToFileURL } = require('url');
const runtime = process.env.CODEX_NODE_MODULES;
if (!runtime) throw new Error('Set CODEX_NODE_MODULES to the bundled node_modules path');
const { chromium } = require(path.join(runtime, 'playwright'));
const root = path.resolve(__dirname, '..');
const folder = path.join(root, 'tests', 'results');
const output = path.join(root, 'tmp', 'test-screenshots');
fs.mkdirSync(output, {recursive:true});
const records = JSON.parse(fs.readFileSync(path.join(folder, 'summary.json'), 'utf8')).results;
const escape = s => s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
(async () => {
  const browser = await chromium.launch({executablePath:'C:/Program Files/Google/Chrome/Application/chrome.exe',headless:true});
  const page = await browser.newPage({viewport:{width:260,height:500},deviceScaleFactor:2});
  for (const r of records.filter(r=>r.label.startsWith('Отчёт:'))) {
    let stdout = fs.readFileSync(path.join(folder,r.output),'utf8').trimEnd();
    const html = '<!doctype html><meta charset="utf-8"><style>body{margin:0}pre{box-sizing:border-box;width:250px;padding:8px;margin:0;font:20px Consolas,monospace;white-space:pre-wrap;overflow-wrap:anywhere;color:black;background:white}</style><pre>'+escape(stdout || '(пустой вывод)')+'</pre>';
    const file = path.join(output,'current.html'); fs.writeFileSync(file,html);
    await page.goto(pathToFileURL(file).href);
    await page.locator('pre').screenshot({path:path.join(output,r.output+'.png')});
  }
  await browser.close();
  console.log('Captured 100 stdout screenshots');
})();
