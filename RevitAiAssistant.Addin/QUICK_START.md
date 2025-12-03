# Быстрый старт - Revit AI Assistant

## Пошаговая инструкция для сборки и установки

### Шаг 1: Проверка путей к Revit API (30 секунд)

1. Запустите `check_revit_paths.bat`
2. Если пути найдены - отлично! Если нет - обновите пути в `RevitAiAssistant.Addin.csproj`

### Шаг 2: Восстановление NuGet пакетов (1 минута)

**В Visual Studio:**
- Откройте `RevitAiAssistant.Addin.csproj`
- Правый клик на проекте → **Manage NuGet Packages**
- Или: **Tools** → **NuGet Package Manager** → **Package Manager Console**
- Выполните: `Install-Package Newtonsoft.Json -Version 13.0.3`

**Альтернатива (если нет Visual Studio):**
- Скачайте [NuGet CLI](https://www.nuget.org/downloads)
- Выполните: `nuget restore`

### Шаг 3: Сборка проекта (30 секунд)

**В Visual Studio:**
1. Выберите конфигурацию **Release** (вверху панели инструментов)
2. **Build** → **Build Solution** (или `Ctrl+Shift+B`)
3. Проверьте, что сборка успешна
4. DLL будет в папке `bin\Release\RevitAiAssistant.Addin.dll`

### Шаг 4: Установка add-in (1 минута)

**Автоматически (рекомендуется):**
1. Запустите `install_addin.bat`
2. Выберите папку установки (1 - пользовательская, 2 - системная)
3. Готово!

**Вручную:**
1. Найдите папку AddIns: `C:\Users\<ВашеИмя>\AppData\Roaming\Autodesk\Revit\Addins\2024\`
2. Скопируйте туда:
   - `bin\Release\RevitAiAssistant.Addin.dll`
   - `RevitAiAssistant.Addin.addin`
   - `packages\Newtonsoft.Json.13.0.3\lib\net45\Newtonsoft.Json.dll`
3. Создайте `config.json` (скопируйте из `config.json.example`) и вставьте ваш API ключ

### Шаг 5: Запуск (30 секунд)

1. Закройте Revit, если открыт
2. Запустите Revit 2024
3. Откройте проект
4. **Add-Ins** → **AI Assistant** → **Показать AI Assistant**
5. Введите команду!

## Итого: ~3-4 минуты

## Что делать, если что-то не работает?

1. **DLL не собирается:**
   - Проверьте пути к Revit API в `.csproj`
   - Убедитесь, что Revit 2024 установлен

2. **NuGet пакеты не восстанавливаются:**
   - Проверьте интернет-соединение
   - Попробуйте установить пакет вручную

3. **Add-in не появляется в Revit:**
   - Проверьте, что все файлы скопированы
   - Убедитесь, что путь в `.addin` файле правильный
   - Перезапустите Revit

4. **Ошибка при запуске:**
   - Проверьте логи Revit
   - Убедитесь, что .NET Framework 4.8 установлен

## Подробные инструкции

См. [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md) для детальной информации.


