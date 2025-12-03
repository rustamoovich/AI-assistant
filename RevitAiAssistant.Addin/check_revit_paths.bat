@echo off
REM Скрипт для проверки путей к Revit API DLL

echo ========================================
echo Проверка путей к Revit API DLL
echo ========================================
echo.

set "REVIT_PATH_64=C:\Program Files\Autodesk\Revit 2024"
set "REVIT_PATH_32=C:\Program Files (x86)\Autodesk\Revit 2024"

echo Проверка стандартных путей...
echo.

REM Проверка 64-bit пути
if exist "%REVIT_PATH_64%\RevitAPI.dll" (
    echo [OK] RevitAPI.dll найден: %REVIT_PATH_64%\RevitAPI.dll
) else (
    echo [НЕ НАЙДЕН] %REVIT_PATH_64%\RevitAPI.dll
)

if exist "%REVIT_PATH_64%\RevitAPIUI.dll" (
    echo [OK] RevitAPIUI.dll найден: %REVIT_PATH_64%\RevitAPIUI.dll
) else (
    echo [НЕ НАЙДЕН] %REVIT_PATH_64%\RevitAPIUI.dll
)

echo.

REM Проверка 32-bit пути
if exist "%REVIT_PATH_32%\RevitAPI.dll" (
    echo [OK] RevitAPI.dll найден: %REVIT_PATH_32%\RevitAPI.dll
) else (
    echo [НЕ НАЙДЕН] %REVIT_PATH_32%\RevitAPI.dll
)

if exist "%REVIT_PATH_32%\RevitAPIUI.dll" (
    echo [OK] RevitAPIUI.dll найден: %REVIT_PATH_32%\RevitAPIUI.dll
) else (
    echo [НЕ НАЙДЕН] %REVIT_PATH_32%\RevitAPIUI.dll
)

echo.
echo ========================================
echo Поиск альтернативных путей...
echo ========================================
echo.

REM Поиск в других возможных местах
for /d %%D in ("C:\Program Files\Autodesk\Revit*") do (
    if exist "%%D\RevitAPI.dll" (
        echo [НАЙДЕН] %%D\RevitAPI.dll
    )
)

for /d %%D in ("C:\Program Files (x86)\Autodesk\Revit*") do (
    if exist "%%D\RevitAPI.dll" (
        echo [НАЙДЕН] %%D\RevitAPI.dll
    )
)

echo.
echo ========================================
echo Рекомендации:
echo ========================================
echo.
echo Если Revit API DLL не найдены:
echo 1. Убедитесь, что Revit 2024 установлен
echo 2. Проверьте путь установки Revit
echo 3. Обновите пути в файле RevitAiAssistant.Addin.csproj
echo.
pause


