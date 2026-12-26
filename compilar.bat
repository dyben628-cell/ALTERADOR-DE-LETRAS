dotnet publish AlteradorLetras.csproj -c Release -r win-x64 --self-contained true -o publish || exit /b
"%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" instalador.iss
