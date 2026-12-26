# CI 失败诊断回读（2026-12-26）
# 本网络下 Actions job log / test-results artifact 下载被 Azure Blob 403 阻断，
# Test 红灯只剩 "Process completed with exit code 1" 一条注解。此脚本在 VSTest
# 之后直接读 trx，把每个失败用例以 ::error:: 工作流命令写到 step 的 stdout，
# 由 GitHub Actions 转成 check-run annotation。不改 workflow、不改测试结论。
param([string]$Dir)

if ([string]::IsNullOrEmpty($Dir) -or -not (Test-Path -LiteralPath $Dir)) { exit 0 }

Get-ChildItem -LiteralPath $Dir -Filter *.trx -ErrorAction SilentlyContinue | ForEach-Object {
    try {
        [xml]$d = Get-Content -LiteralPath $_.FullName -Raw
        $ns = New-Object System.Xml.XmlNamespaceManager($d.NameTable)
        $ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')
        $fails = $d.SelectNodes('//t:UnitTestResult[@outcome="Failed"]', $ns)
        foreach ($f in $fails) {
            $n = $f.GetAttribute('testName')
            $m = $f.SelectSingleNode('t:Output/t:ErrorInfo/t:Message', $ns)
            $txt = if ($null -ne $m) { $m.InnerText } else { '(no message)' }
            # 工作流命令转义：% -> %25, CR -> %0D, LF -> %0A
            $txt = $txt -replace '%', '%25' -replace "`r", '%0D' -replace "`n", '%0A'
            if ($txt.Length -gt 400) { $txt = $txt.Substring(0, 400) }
            Write-Output ('::error::TRXFAIL ' + $n + ' -> ' + $txt)
        }
    } catch {
        # 诊断失败绝不影响测试结论
    }
}
