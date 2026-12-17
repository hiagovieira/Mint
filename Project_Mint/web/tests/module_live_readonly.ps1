param([string]$Base='http://127.0.0.1:5080')
# Compatibility entry point: strictly read-only native transport validation.
# Does not read SQL credentials, log in, change connection settings or write hardware.
$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$settings=Get-Content -LiteralPath (Join-Path $workspace 'web/App_Data/module-connection.json') -Raw | ConvertFrom-Json
if(-not $settings.port){throw 'Select a USB COM port before native transport validation.'}
& (Join-Path $PSScriptRoot 'module_transport_readonly.ps1') -Port $settings.port -BaudRate $settings.baudRate -Ip $settings.ip
