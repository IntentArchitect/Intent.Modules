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

# Files go on the command line relative to their common folder, keeping it well under Windows' length limit.
$baseDirectory = $files[0].DirectoryName
while (@($files | Where-Object { -not $_.FullName.StartsWith($baseDirectory + [IO.Path]::DirectorySeparatorChar) }).Count) {
    $baseDirectory = Split-Path $baseDirectory -Parent
}
$relativePaths = @($files | ForEach-Object { [IO.Path]::GetRelativePath($baseDirectory, $_.FullName) })

# Sign CLI's DefaultAzureCredential reads the service principal from these.
$env:AZURE_CLIENT_ID = $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CLIENT_ID
$env:AZURE_TENANT_ID = $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_TENANT_ID
$env:AZURE_CLIENT_SECRET = $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CLIENT_SECRET

$stopwatch = [Diagnostics.Stopwatch]::StartNew()
& sign code azure-key-vault @relativePaths `
    --base-directory $baseDirectory `
    --max-concurrency $MaxConcurrency `
    --description 'Intent Architect' `
    --description-url $env:AZURE_SIGN_TOOL_DESCRIPTION_URL `
    --timestamp-url $TimestampUrl `
    --azure-key-vault-url $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_URL `
    --azure-key-vault-certificate $env:AZURE_SIGN_TOOL_AZURE_KEY_VAULT_CERTIFICATE
if ($LASTEXITCODE -ne 0) { throw "sign exited with code $LASTEXITCODE" }
Write-Host "Signed $($files.Count) files in $($stopwatch.Elapsed)"
