#!/usr/bin/env pwsh
# Signs every unsigned file matching -Include under -Root with one parallel Sign CLI call.
# Key Vault settings come from AZURE_SIGN_TOOL_* env vars; Sign CLI must already be installed.
param(
    [Parameter(Mandatory = $true)][string[]]$Root,
    [string[]]$Include = @('*.dll', '*.exe'),
    [int]$MaxConcurrency = 16,
    [string]$TimestampUrl = 'http://timestamp.digicert.com'
)

$ErrorActionPreference = 'Stop'

$required = 'CERTIFICATE', 'CLIENT_ID', 'CLIENT_SECRET', 'TENANT_ID', 'URL'
foreach ($name in $required) {
    if (-not [Environment]::GetEnvironmentVariable("AZURE_SIGN_TOOL_AZURE_KEY_VAULT_$name")) { throw "AZURE_SIGN_TOOL_AZURE_KEY_VAULT_$name is not set" }
}
if (-not $env:AZURE_SIGN_TOOL_DESCRIPTION_URL) { throw 'AZURE_SIGN_TOOL_DESCRIPTION_URL is not set' }
Write-Host "##vso[task.setsecret]$($env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CLIENT_SECRET)"

$files = foreach ($r in $Root) {
    Get-ChildItem -Path $r -Include $Include -Recurse -File -ErrorAction SilentlyContinue
}
$files = @($files | Where-Object { $_ } | Sort-Object FullName -Unique)

if ($IsWindows) {
    $files = @($files | Where-Object { (Get-AuthenticodeSignature -LiteralPath $_.FullName).Status -ne 'Valid' })
}

Write-Host "Files to sign: $($files.Count)"
if ($files.Count -eq 0) { return }

$baseDirectory = [IO.Path]::GetPathRoot($files[0].FullName)
$fileList = Join-Path ([IO.Path]::GetTempPath()) "sign-files-$([guid]::NewGuid().ToString('N')).txt"
try {
    $files | ForEach-Object { [IO.Path]::GetRelativePath($baseDirectory, $_.FullName) -replace '\\', '/' } | Set-Content -Path $fileList

    $stopwatch = [Diagnostics.Stopwatch]::StartNew()
    & sign code azure-key-vault `
        --file-list $fileList `
        --base-directory $baseDirectory `
        --max-concurrency $MaxConcurrency `
        --description 'Intent Architect' `
        --description-url $env:AZURE_SIGN_TOOL_DESCRIPTION_URL `
        --timestamp-url $TimestampUrl `
        --azure-key-vault-url $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_URL `
        --azure-key-vault-certificate $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CERTIFICATE `
        --azure-key-vault-client-id $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CLIENT_ID `
        --azure-key-vault-tenant-id $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_TENANT_ID `
        --azure-key-vault-client-secret $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CLIENT_SECRET
    if ($LASTEXITCODE -ne 0) { throw "sign exited with code $LASTEXITCODE" }
    Write-Host "Signed $($files.Count) files in $($stopwatch.Elapsed)"
}
finally {
    Remove-Item $fileList -ErrorAction SilentlyContinue
}
