$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RootDir = Split-Path -Parent $ScriptDir
$SlnPath = Join-Path $RootDir "De03.sln"
$ToolProjPath = Join-Path $ScriptDir "ToolXuatBai_De03.csproj"
$DocsDir = Join-Path $RootDir "docs"
$PayloadZipPath = Join-Path $DocsDir "De03Payload.zip"
$LegacyPayloadPath = Join-Path $ScriptDir "De03Payload.zip"
$OutputExePath = Join-Path $RootDir "Tool_De03.exe"

# 1. Locate MSBuild.exe
$msbuild = Get-ChildItem "C:\Program Files*\Microsoft Visual Studio\*\*\MSBuild\Current\Bin\MSBuild.exe" -ErrorAction SilentlyContinue |
    Select-Object -First 1 -ExpandProperty FullName
if (-not $msbuild) {
    $cmd = Get-Command msbuild -ErrorAction SilentlyContinue
    if ($cmd) { $msbuild = $cmd.Source }
}
if (-not $msbuild) {
    throw "MSBuild.exe not found."
}
Write-Host "Using MSBuild: $msbuild"

# 2. Rebuild De03.sln to ensure zero compilation errors
Write-Host "Rebuilding De03.sln (Debug|AnyCPU)..."
& $msbuild $SlnPath /t:Rebuild /p:Configuration=Debug /p:Platform="Any CPU" /m /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "Failed to build De03.sln (exit code $LASTEXITCODE)."
}

# 3. Create docs\De03Payload.zip (excluding bin, obj, .vs, *.user, ToolSource)
Write-Host "Creating docs\De03Payload.zip..."
if (-not (Test-Path $DocsDir)) {
    New-Item -ItemType Directory -Path $DocsDir -Force | Out-Null
}
if (Test-Path $LegacyPayloadPath) {
    Remove-Item $LegacyPayloadPath -Force
}
if (Test-Path $PayloadZipPath) {
    Remove-Item $PayloadZipPath -Force
}

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Add-FileToZip {
    param(
        [System.IO.Compression.ZipArchive]$Zip,
        [string]$FilePath,
        [string]$EntryName
    )
    $entryNameNormalized = $EntryName.Replace('\', '/')
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
        $Zip,
        $FilePath,
        $entryNameNormalized,
        [System.IO.Compression.CompressionLevel]::Optimal
    ) | Out-Null
}

$zip = [System.IO.Compression.ZipFile]::Open($PayloadZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    # Root files
    Add-FileToZip -Zip $zip -FilePath (Join-Path $RootDir "De03.sln") -EntryName "De03.sln"
    Add-FileToZip -Zip $zip -FilePath (Join-Path $RootDir "QLSach_ThiWinform_2026.sql") -EntryName "QLSach_ThiWinform_2026.sql"

    # De03 project files (exclude bin, obj, .vs, *.user)
    $de03Dir = Join-Path $RootDir "De03"
    $de03Files = Get-ChildItem -Path $de03Dir -Recurse -File | Where-Object {
        $rel = $_.FullName.Substring($RootDir.Length + 1)
        ($rel -notmatch '(^|\\)(bin|obj|\.vs)(\\|$)') -and ($_.Extension -ne '.user')
    }
    foreach ($f in $de03Files) {
        $rel = $f.FullName.Substring($RootDir.Length + 1)
        Add-FileToZip -Zip $zip -FilePath $f.FullName -EntryName $rel
    }

    # packages directory for offline Visual Studio builds
    $packagesDir = Join-Path $RootDir "packages"
    if (Test-Path $packagesDir) {
        $pkgFiles = Get-ChildItem -Path $packagesDir -Recurse -File
        foreach ($f in $pkgFiles) {
            $rel = $f.FullName.Substring($RootDir.Length + 1)
            Add-FileToZip -Zip $zip -FilePath $f.FullName -EntryName $rel
        }
    }
}
finally {
    $zip.Dispose()
}

Write-Host "Payload size: $((Get-Item $PayloadZipPath).Length) bytes"

# 4. Build ToolXuatBai_De03.csproj (Release|AnyCPU)
Write-Host "Building ToolXuatBai_De03.csproj (Release|AnyCPU)..."
& $msbuild $ToolProjPath /t:Rebuild /p:Configuration=Release /p:Platform="AnyCPU" /m /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "Failed to build ToolXuatBai_De03.csproj (exit code $LASTEXITCODE)."
}

# 5. Copy to root Tool_De03.exe
$builtExe = Join-Path $ScriptDir "bin\Release\Tool_De03.exe"
Copy-Item -Path $builtExe -Destination $OutputExePath -Force
Write-Host "Updated $OutputExePath ($((Get-Item $OutputExePath).Length) bytes)"
