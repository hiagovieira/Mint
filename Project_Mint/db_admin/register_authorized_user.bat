@echo off
set SQLCMD="C:\Program Files (x86)\Microsoft SQL Server\100\Tools\Binn\SqlCmd.exe"
set NEW_DB_USER=%1

if [%NEW_DB_USER%]==[] (
	echo This script takes 1 argument: the username to register (DOMAIN\USER)
	exit /B 1
)

%SQLCMD% -E -S "%computername%\SQLEXPRESS" -v USERNAME=%NEW_DB_USER% -i "register_authorized_user.sql"
if "%ERRORLEVEL%"=="0" (
	echo User successfully registered.
	exit /B 0
) else (
	echo User registration failed.
	exit /B 1
)
