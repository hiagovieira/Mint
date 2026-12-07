@echo off
setlocal
cd /d "%~dp0"
echo.
echo VIJA - Central de licencas SLI
echo Abra http://127.0.0.1:5081 no navegador.
echo Em instalacao nova: login admin; a senha temporaria aparece neste terminal.
echo Depois configure o administrador responsavel e o e-mail aprovador.
echo Contas ja existentes sao preservadas.
echo Mantenha esta janela aberta enquanto usar o painel.
echo.
dotnet run --project "%~dp0Vija.Admin.csproj"
if errorlevel 1 (
 echo.
 echo Nao foi possivel iniciar. Confira a mensagem acima e se a porta 5081 esta livre.
 pause
)
endlocal
