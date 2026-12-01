#!/usr/bin/env pwsh
# Signs the DLLs inside every .imod in -ArtifactsFolder with one Sign CLI call, then writes them back into the archives.
param(
    [Parameter(Mandatory = $true)][string]$ArtifactsFolder,
    [Parameter(Mandatory = $true)][string]$SignFilesScript
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

$archives = @(Get-ChildItem -Path $ArtifactsFolder -File | Where-Object { $_.Extension -eq '.imod' })
$workRoot = Join-Path ([IO.Path]::GetTempPath()) "sign-artifacts-$([guid]::NewGuid().ToString('N'))"
$map = @()

try {
    $i = 0
    foreach ($archive in $archives) {
        $extractDir = Join-Path $workRoot ($i++)
        $zip = [IO.Compression.ZipFile]::OpenRead($archive.FullName)
        try {
            $entries = @($zip.Entries | Where-Object { $_.FullName -like '*.dll' })
            foreach ($entry in $entries) {
                $target = Join-Path $extractDir $entry.FullName
                New-Item -ItemType Directory -Force -Path (Split-Path $target) | Out-Null
                [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $target)
                $map += [pscustomobject]@{ Archive = $archive.FullName; Entry = $entry.FullName; File = $target }
            }
        }
        finally { $zip.Dispose() }
    }

    Write-Host "DLLs extracted from $($archives.Count) archives: $($map.Count)"
    if ($map.Count -eq 0) { return }

    & $SignFilesScript -Root $workRoot -Include '*.dll'

    foreach ($group in ($map | Group-Object Archive)) {
        $zip = [IO.Compression.ZipFile]::Open($group.Name, 'Update')
        try {
            foreach ($item in $group.Group) {
                $zip.GetEntry($item.Entry).Delete()
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $item.File, $item.Entry, 'Optimal')
            }
        }
        finally { $zip.Dispose() }
    }
}
finally {
    Remove-Item $workRoot -Recurse -Force -ErrorAction SilentlyContinue
}
