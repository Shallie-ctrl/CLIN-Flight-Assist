#ifndef PublishRoot
#define PublishRoot "App"
#endif
[Setup]
AppId=CLIN.FlightAssist
AppName=Flight Assist
AppVersion=0.5.46
DefaultDirName={localappdata}\Programs\Flight Assist
DefaultGroupName=Flight Assist
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\CLIN.FlightAssist.exe
SetupIconFile=src\FlightAssist.ico
OutputDir=Installer
OutputBaseFilename=CLIN-Flight-Assist-0.5.46-Setup
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
UsePreviousAppDir=yes
DisableDirPage=no
AlwaysShowDirOnReadyPage=yes
InfoBeforeFile=INSTALL.txt

[Languages]
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[InstallDelete]
Type: files; Name: "{userprograms}\CLIN Flight Assist.lnk"; Check: not FreshInstall
Type: files; Name: "{localappdata}\CLIN\FlightAssist\tray.flag"; Check: FreshInstall

[Files]
Source: "github.txt"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "{#PublishRoot}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "README.md"; DestDir: "{app}"
Source: "START_0.5.46.txt"; DestDir: "{app}"
Source: "COMMANDER.md"; DestDir: "{app}"
Source: "DECKPLAENE.csv"; DestDir: "{app}"
Source: "LICENSE"; DestDir: "{app}"
Source: "NOTICE"; DestDir: "{app}"
Source: "SDK_VERSION.md"; DestDir: "{app}"

[Icons]
Name: "{userprograms}\Flight Assist"; Filename: "{app}\CLIN.FlightAssist.exe"; WorkingDir: "{app}"

[Run]
Filename: "{app}\CLIN.FlightAssist.exe"; Description: "{cm:LaunchProgram,Flight Assist}"; Flags: nowait postinstall skipifsilent

[Code]
var
  NewInstall: Boolean;

function InitializeSetup(): Boolean;
begin
  NewInstall := not RegKeyExists(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\CLIN.FlightAssist_is1');
  Result := True;
end;

function FreshInstall(): Boolean;
begin
  Result := NewInstall;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  RunValue: String;
begin
  if CurUninstallStep = usUninstall then
    if RegQueryStringValue(HKCU,'Software\Microsoft\Windows\CurrentVersion\Run','CLIN.FlightAssist',RunValue) then
      if CompareText(RunValue, '"' + ExpandConstant('{app}\CLIN.FlightAssist.exe') + '"') = 0 then
        RegDeleteValue(HKCU,'Software\Microsoft\Windows\CurrentVersion\Run','CLIN.FlightAssist');
end;
