# build.ps1 – MeowTris full build + installer
# Usage: powershell -ExecutionPolicy Bypass -File build.ps1
# Requires: .NET 8 SDK and Inno Setup (iscc.exe)

$Root   = Split-Path -Parent $MyInvocation.MyCommand.Definition
$Proj   = Join-Path $Root "MeowTris.csproj"
$OutDir = Join-Path $Root "publish\game"
$InstSrc = Join-Path $Root "Installer\MeowTrisSetup.iss"
$InstOut = Join-Path $Root "publish\installer"

Write-Host ""
Write-Host "================================" -ForegroundColor Magenta
Write-Host "   MeowTris Build Script" -ForegroundColor Magenta
Write-Host "================================" -ForegroundColor Magenta
Write-Host ""

# Step 1: Publish the game as a single-file self-contained exe
Write-Host "[1/2] Publishing game..." -ForegroundColor Cyan
dotnet publish $Proj -c Release -r win-x64 --self-contained true `
    /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true `
    -o $OutDir

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build FAILED." -ForegroundColor Red
    exit 1
}
Write-Host "  Game published to: $OutDir" -ForegroundColor Green

# Step 2: Build the installer
Write-Host ""
Write-Host "[2/2] Building installer..." -ForegroundColor Cyan

# Find iscc.exe
$iscc = "iscc"
$candidates = @(
    "C:\Program Files (x86)\Inno Setup 6\iscc.exe",
    "C:\Program Files\Inno Setup 6\iscc.exe",
    "C:\Program Files (x86)\Inno Setup 5\iscc.exe"
)
foreach ($c in $candidates) {
    if (Test-Path $c) { $iscc = $c; break }
}

if (!(Test-Path $iscc -ErrorAction SilentlyContinue)) {
    Write-Host "  [WARN] Inno Setup (iscc.exe) not found. Skipping installer build." -ForegroundColor Yellow
    Write-Host "         Download from: https://jrsoftware.org/isdl.php" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "  Game EXE is at: $OutDir\MeowTris.exe" -ForegroundColor Green
} else {
    & $iscc $InstSrc
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  Installer built at: $InstOut\MeowTrisSetup.exe" -ForegroundColor Green
    } else {
        Write-Host "  Installer build failed." -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "================================" -ForegroundColor Magenta
Write-Host "   Done!" -ForegroundColor Magenta
Write-Host "================================" -ForegroundColor Magenta
