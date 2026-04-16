# fingerprint.ps1
# Generates a SHA256 hardware fingerprint from CPU, Motherboard, and Disk IDs.
# Run this on the DEVELOPER machine and paste the output into MeowTrisSetup.iss

$cpu   = (Get-WmiObject -Class Win32_Processor | Select-Object -First 1).ProcessorId.Trim()
$mobo  = (Get-WmiObject -Class Win32_BaseBoard | Select-Object -First 1).SerialNumber.Trim()
$disk  = (Get-WmiObject -Class Win32_DiskDrive  | Select-Object -First 1).SerialNumber.Trim()

$raw   = "$cpu|$mobo|$disk"
$bytes = [System.Text.Encoding]::UTF8.GetBytes($raw)
$sha   = [System.Security.Cryptography.SHA256]::Create()
$hash  = ($sha.ComputeHash($bytes) | ForEach-Object { $_.ToString("x2") }) -join ""

Write-Host ""
Write-Host "=== MeowTris Developer Fingerprint ==="
Write-Host "CPU ID  : $cpu"
Write-Host "MOBO SN : $mobo"
Write-Host "Disk SN : $disk"
Write-Host "Raw     : $raw"
Write-Host ""
Write-Host "FINGERPRINT (copy this into MeowTrisSetup.iss):"
Write-Host $hash
Write-Host ""
