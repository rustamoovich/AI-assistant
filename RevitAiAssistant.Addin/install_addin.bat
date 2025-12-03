@echo off
REM Скрипт для автоматической установки Revit AI Assistant add-in
REM Требует прав администратора для установки в системную папку

echo ========================================
echo Установка Revit AI Assistant Add-in
echo ========================================
echo.

REM Определяем путь к папке AddIns (Revit 2024)
set "ADDINS_USER=%APPDATA%\Autodesk\Revit\Addins\2024"
set "ADDINS_SYSTEM=%ProgramData%\Autodesk\Revit\Addins\2024"

REM Определяем путь к собранному DLL
set "SOURCE_DIR=%~dp0bin\Release"
if not exist "%SOURCE_DIR%\RevitAiAssistant.Addin.dll" (
    set "SOURCE_DIR=%~dp0bin\Debug"
)

if not exist "%SOURCE_DIR%\RevitAiAssistant.Addin.dll" (
    echo ОШИБКА: DLL не найден в bin\Release или bin\Debug
    echo Пожалуйста, сначала соберите проект!
    pause
    exit /b 1
)

echo Найден DLL: %SOURCE_DIR%\RevitAiAssistant.Addin.dll
echo.

REM Создаем папку AddIns, если её нет
if not exist "%ADDINS_USER%" (
    echo Создание папки: %ADDINS_USER%
    mkdir "%ADDINS_USER%"
)

echo Выберите место установки:
echo 1. Пользовательская папка (рекомендуется): %ADDINS_USER%
echo 2. Системная папка (требует прав администратора): %ADDINS_SYSTEM%
echo.
set /p choice="Введите номер (1 или 2): "

if "%choice%"=="1" (
    set "TARGET_DIR=%ADDINS_USER%"
) else if "%choice%"=="2" (
    set "TARGET_DIR=%ADDINS_SYSTEM%"
    if not exist "%TARGET_DIR%" (
        mkdir "%TARGET_DIR%"
    )
) else (
    echo Неверный выбор. Используется пользовательская папка.
    set "TARGET_DIR=%ADDINS_USER%"
)

echo.
echo Копирование файлов в: %TARGET_DIR%
echo.

REM Копируем DLL
copy /Y "%SOURCE_DIR%\RevitAiAssistant.Addin.dll" "%TARGET_DIR%\"
if %errorlevel% neq 0 (
    echo ОШИБКА: Не удалось скопировать DLL
    pause
    exit /b 1
)
echo [OK] RevitAiAssistant.Addin.dll

REM Копируем .addin файл
copy /Y "%~dp0RevitAiAssistant.Addin.addin" "%TARGET_DIR%\"
if %errorlevel% neq 0 (
    echo ОШИБКА: Не удалось скопировать .addin файл
    pause
    exit /b 1
)
echo [OK] RevitAiAssistant.Addin.addin

REM Копируем Newtonsoft.Json.dll
set "NUGET_DLL=%~dp0packages\Newtonsoft.Json.13.0.3\lib\net45\Newtonsoft.Json.dll"
if exist "%NUGET_DLL%" (
    copy /Y "%NUGET_DLL%" "%TARGET_DIR%\"
    echo [OK] Newtonsoft.Json.dll
) else (
    echo [ПРЕДУПРЕЖДЕНИЕ] Newtonsoft.Json.dll не найден. Убедитесь, что NuGet пакеты восстановлены.
)

REM Копируем пример конфигурации
if exist "%~dp0config.json.example" (
    if not exist "%TARGET_DIR%\config.json" (
        copy /Y "%~dp0config.json.example" "%TARGET_DIR%\config.json"
        echo [OK] config.json (создан из примера)
        echo.
        echo ВАЖНО: Откройте config.json и вставьте ваш OpenAI API ключ!
    ) else (
        echo [INFO] config.json уже существует, не перезаписываем
    )
)

echo.
echo ========================================
echo Установка завершена!
echo ========================================
echo.
echo Файлы скопированы в: %TARGET_DIR%
echo.
echo Следующие шаги:
echo 1. Откройте config.json и вставьте ваш OpenAI API ключ (если используете файл конфигурации)
echo 2. Перезапустите Revit 2024
echo 3. Перейдите в Add-Ins -^> AI Assistant -^> Показать AI Assistant
echo.
pause


