; Inno Setup script for WorkReport Tracker
; Compile on Windows 11 with Inno Setup 6:
;   ISCC.exe installer\WorkReportTracker.iss

#define MyAppName "WorkReport Tracker"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "WorkReport Tracker"
#define MyAppExeName "WorkReportTracker.exe"
#ifndef MyPublishDir
  #define MyPublishDir "..\artifacts\publish\win-x64"
#endif
#define MyBrandingDir "..\assets\branding"

[Setup]
AppId={{9B0A8D8F-1A93-47D7-BD43-CCAB63E1B8AA}
AppName={#MyAppName}
AppVerName={#MyAppName} {#MyAppVersion}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppComments=Локальное приложение для учета рабочего времени, задач и отчетов
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=..\artifacts\installer
OutputBaseFilename=WorkReportTracker-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
WizardImageFile={#MyBrandingDir}\installer-sidebar.bmp
WizardSmallImageFile={#MyBrandingDir}\installer-small.bmp
SetupIconFile={#MyBrandingDir}\app-icon.ico
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#MyAppExeName}
ShowLanguageDialog=no
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=Installer for {#MyAppName}
VersionInfoProductName={#MyAppName}

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные задачи:"; Flags: unchecked

[Files]
Source: "{#MyPublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить {#MyAppName}"; Flags: nowait postinstall skipifsilent

[Messages]
russian.WelcomeLabel1=Добро пожаловать в установку WorkReport Tracker
russian.WelcomeLabel2=Этот мастер установит WorkReport Tracker на ваш компьютер с Windows 11 и создаст ярлыки для быстрого запуска.
russian.FinishedHeadingLabel=Установка завершена
russian.FinishedLabel=WorkReport Tracker успешно установлен и готов к работе.
