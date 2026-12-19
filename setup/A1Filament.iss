#define Version "1.0.0"
[Setup]
AppId={{61968D64-BF95-434F-B0AC-A59633EC8168}
AppName=A1Filament
AppVersion={#Version}
AppPublisher=Econty
AppPublisherURL=https://github.com/Econty/A1Filament
AppSupportURL=https://github.com/Econty/A1Filament/issues
DefaultDirName={localappdata}\Programs\A1Filament
DefaultGroupName=A1Filament
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableWelcomePage=no
WizardStyle=modern
SetupIconFile=..\assets\A1Filament.ico
UninstallDisplayIcon={app}\A1Filament.exe
OutputDir=..\dist
OutputBaseFilename=A1Filament-Setup-{#Version}
Compression=lzma2
SolidCompression=yes
MinVersion=10.0
ShowLanguageDialog=yes
AppMutex=Local\A1Filament_1
CloseApplications=no
VersionInfoVersion={#Version}.0
VersionInfoProductName=A1Filament
[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
[Files]
Source: "..\dist\A1Filament.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.ru.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\A1Filament"; Filename: "{app}\A1Filament.exe"
Name: "{autodesktop}\A1Filament"; Filename: "{app}\A1Filament.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\A1Filament.exe"; Description: "{cm:LaunchProgram,A1Filament}"; Flags: nowait postinstall skipifsilent
[Code]
procedure CurUninstallStepChanged(Step: TUninstallStep);
var Value: String;
begin
  if Step = usUninstall then
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'A1Filament', Value) then
      if Pos('"' + ExpandConstant('{app}\A1Filament.exe') + '"', Value) = 1 then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'A1Filament');
end;
