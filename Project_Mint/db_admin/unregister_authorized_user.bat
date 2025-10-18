@echo off
set SQLCMD="C:\Program Files (x86)\Microsoft SQL Server\100\Tools\Binn\SqlCmd.exe"
set DB_USER_TO_DELETE=%1

if [%DB_USER_TO_DELETE%]==[] (
	echo This script takes 1 argument: the username to unregister (DOMAIN\USER)
	exit /B 1
)

%SQLCMD% -E -S "%computername%\SQLEXPRESS" -v USERNAME=%DB_USER_TO_DELETE% -i "unregister_authorized_user.sql"
if "%ERRORLEVEL%"=="0" (
	echo User successfully removed.
	exit /B 0
) else (
	echo User removal failed.
	exit /B 1
)
