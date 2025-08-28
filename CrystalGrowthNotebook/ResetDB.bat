@echo off
set MIGRATION_NAME=%1
if "%MIGRATION_NAME%"=="" (
    set MIGRATION_NAME=AutoMigration
)
dotnet ef database drop --force --no-build
if exist "Migrations\" (
    del /Q "Migrations\*"
)
pause
dotnet ef migrations add %MIGRATION_NAME%
dotnet ef database update
pause