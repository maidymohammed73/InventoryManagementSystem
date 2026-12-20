@echo off
set "DOTNET_ROOT(x86)=C:\Program Files (x86)\dotnet"
set "DOTNET_ROOT_X86=C:\Program Files (x86)\dotnet"
start "" /D "%~dp0Release_App" "%~dp0Release_App\InventoryManagementSystem.exe"
