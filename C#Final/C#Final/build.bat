for %%I in ("%~dp0.") do set "ProjectName=%%~nxI"
dotnet publish -r win-x64 --self-contained true /p:PublishSingleFile=true -c Release
cd bin/Release/net9.0-windows/win-x64
"%ProjectName%.exe"