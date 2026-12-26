[Setup]
AppName=ALTERADOR DE LETRAS
AppVersion=1.0
AppPublisher=Joseph Tineo
AppComments=MUNDO ALTERNO CON IA
DefaultDirName={autopf}\Alterador de Letras
DefaultGroupName=ALTERADOR DE LETRAS
OutputBaseFilename=AlteradorDeLetras_Setup_1.0
ArchitecturesInstallIn64BitMode=x64compatible
[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: recursesubdirs
[Icons]
Name: "{group}\ALTERADOR DE LETRAS"; Filename: "{app}\AlteradorLetras.exe"
Name: "{autodesktop}\ALTERADOR DE LETRAS"; Filename: "{app}\AlteradorLetras.exe"
