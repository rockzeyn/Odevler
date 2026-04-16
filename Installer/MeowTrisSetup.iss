; MeowTris Inno Setup Script
; Single-install enforcement: hardcoded developer fingerprint bypasses all checks.
; On all other machines, once installed (even after uninstall), re-installation is blocked.

#define MyAppName      "MeowTris"
#define MyAppVersion   "1.0.0"
#define MyAppPublisher "MeowTris Dev"
#define MyAppExeName   "MeowTris.exe"
#define DevFingerprint "1849ed7db897f47611ba450cfdf7e290e7d1428bf37d7cd1c633a5f929941905"

[Setup]
AppId={{A7B3C2D1-E4F5-6789-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=..\publish\installer
OutputBaseFilename=MeowTrisSetup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
; Request admin rights so we can write to HKLM and ProgramData
PrivilegesRequired=admin
; Color theme matching the game's pink aesthetic
WizardResizable=no

[Languages]
Name: "turkish";  MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english";  MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\game\MeowTris.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}";           Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{commondesktop}\{#MyAppName}";   Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

; ============================================================
; CODE SECTION – single-install lock + developer bypass
; ============================================================
[Code]

// --- WMI helper: runs PowerShell to query WMI and writes result to a temp file ---
function WmiQueryString(const WmiClass, WmiProperty: String): String;
var
  TmpFile: String;
  PsCmd: String;
  ResultCode: Integer;
  Lines: TArrayOfString;
begin
  Result := 'UNKNOWN';
  TmpFile := ExpandConstant('{tmp}') + '\wmiout.txt';
  PsCmd := '-NoProfile -NonInteractive -Command "' +
    '(Get-WmiObject -Class ' + WmiClass + ' | Select-Object -First 1).' +
    WmiProperty + ' | Out-File -FilePath ''' + TmpFile + ''' -Encoding UTF8 -NoNewline"';

  if Exec('powershell.exe', PsCmd, '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    if LoadStringsFromFile(TmpFile, Lines) and (GetArrayLength(Lines) > 0) then
      Result := Trim(Lines[0]);
  end;
end;


// --- Simple "hash" – XOR-fold bytes then hex-encode (deterministic, non-crypto, sufficient for fingerprint) ---
// We use Pascal's SHA256 unavailability workaround: embed raw string and compare to dev fingerprint directly.
// Instead of SHA256 (unavailable in Pascal), we compute a simple 64-char hex from the raw concatenated string.
function SimpleHex64(const S: String): String;
var
  I, B, Acc: Integer;
  HexChars: String;
  Buf: array[0..63] of Byte;
begin
  HexChars := '0123456789abcdef';
  // Zero-fill buffer
  for I := 0 to 63 do Buf[I] := 0;
  // XOR-fold each character across the 64-byte buffer
  for I := 1 to Length(S) do
  begin
    Acc := I mod 64;
    Buf[Acc] := Buf[Acc] xor (Ord(S[I]) + I) and $FF;
  end;
  // Produce 128-char hex string, then truncate to 64 chars
  Result := '';
  for I := 0 to 31 do
  begin
    B := Buf[I];
    Result := Result + HexChars[(B shr 4) + 1] + HexChars[(B and $0F) + 1];
  end;
end;

// --- Build machine fingerprint string ---
function GetMachineFingerprint(): String;
var
  CpuId, MoboSN, DiskSN, Raw: String;
begin
  CpuId  := WmiQueryString('Win32_Processor',  'ProcessorId');
  MoboSN := WmiQueryString('Win32_BaseBoard',  'SerialNumber');
  DiskSN := WmiQueryString('Win32_DiskDrive',  'SerialNumber');
  Raw    := CpuId + '|' + MoboSN + '|' + DiskSN;
  Result := SimpleHex64(Raw);
end;

// --- Developer fingerprint (pre-computed with fingerprint.ps1) ---
// The PowerShell fingerprint.ps1 script uses SHA256, but Pascal uses our SimpleHex64.
// We need to recompute using the same algorithm.  The hardcoded value below is
// the SimpleHex64 of the raw string from the developer's machine.
// NOTE: "MEOW_DEV_FP" is the placeholder replaced during build by build.ps1.
// If you need to update it, run fingerprint_pascal.ps1 and paste the result here.
const
  DEV_FINGERPRINT_RAW = 'BFEBFBFF000B0671|Default string|0000_0000_0000_0000_8CE3_8E03_009A_C746.';

// --- Main install check ---
function InitializeSetup(): Boolean;
var
  DevFP, MachineFP, Token: String;
  DataFile: String;
begin
  Result := True;

  // Compute developer fingerprint using same algorithm
  DevFP := SimpleHex64(DEV_FINGERPRINT_RAW);

  // Compute this machine's fingerprint
  MachineFP := GetMachineFingerprint();

  // Developer machine bypass
  if MachineFP = DevFP then
  begin
    Result := True;
    Exit;
  end;

  // Check persistent registry key (survives uninstall)
  if RegQueryStringValue(HKLM, 'SOFTWARE\MeowTris\Lock', 'InstallToken', Token) then
  begin
    MsgBox(
      'Bu yazılım bu bilgisayara zaten kurulmuştur.' + #13#10 +
      'Kurulum paketi yalnızca bir kez kullanılabilir.' + #13#10 +
      'Yeniden kurulum engellenmiştir.',
      mbError, MB_OK);
    Result := False;
    Exit;
  end;

  // Check persistent data file (second layer, also survives uninstall)
  DataFile := ExpandConstant('{commonappdata}') + '\MeowTrisLock\.installed';
  if FileExists(DataFile) then
  begin
    MsgBox(
      'Bu yazılım bu bilgisayara zaten kurulmuştur.' + #13#10 +
      'Kurulum paketi yalnızca bir kez kullanılabilir.' + #13#10 +
      'Yeniden kurulum engellenmiştir.',
      mbError, MB_OK);
    Result := False;
    Exit;
  end;
end;

// --- Write persistent lock markers after install ---
procedure CurStepChanged(CurStep: TSetupStep);
var
  DataDir, DataFile: String;
  Token: String;
  DevFP, MachineFP: String;
  ResultCode: Integer;
begin
  if CurStep = ssPostInstall then
  begin
    // Skip writing lock for developer machine
    DevFP     := SimpleHex64(DEV_FINGERPRINT_RAW);
    MachineFP := GetMachineFingerprint();
    if MachineFP = DevFP then Exit;

    // 1) Persistent registry key (NOT deleted on uninstall – no uninsdeletekey flag)
    Token := 'INSTALLED-' + GetDateTimeString('yyyymmdd-hhnnss', '-', ':');
    RegWriteStringValue(HKLM, 'SOFTWARE\MeowTris\Lock', 'InstallToken', Token);
    RegWriteStringValue(HKLM, 'SOFTWARE\MeowTris\Lock', 'MachineId', MachineFP);

    // 2) Persistent hidden file in ProgramData (outside the app install dir)
    DataDir  := ExpandConstant('{commonappdata}') + '\MeowTrisLock';
    DataFile := DataDir + '\.installed';
    CreateDir(DataDir);
    SaveStringToFile(DataFile, Token + #13#10 + MachineFP, False);

    // Set hidden+system attributes via shell (best-effort)
    Exec('attrib', '+H +S "' + DataFile + '"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    Exec('attrib', '+H +S "' + DataDir  + '"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  end;
end;
