# Инструкции по сборке и установке Revit AI Assistant

## Шаг 1: Проверка путей к Revit API DLL

Перед сборкой проекта необходимо убедиться, что пути к Revit API DLL корректны для вашей системы.

### Стандартные пути установки Revit 2024:

- **64-bit система**: `C:\Program Files\Autodesk\Revit 2024\`
- **32-bit система**: `C:\Program Files (x86)\Autodesk\Revit 2024\`

### Как проверить путь:

1. Откройте Проводник Windows
2. Перейдите в `C:\Program Files\Autodesk\` или `C:\Program Files (x86)\Autodesk\`
3. Найдите папку `Revit 2024`
4. Убедитесь, что там есть файлы:
   - `RevitAPI.dll`
   - `RevitAPIUI.dll`

### Обновление путей в проекте:

1. Откройте файл `RevitAiAssistant.Addin.csproj` в текстовом редакторе или Visual Studio
2. Найдите строки с `<HintPath>` для RevitAPI и RevitAPIUI (строки 51 и 55)
3. Обновите пути, если они отличаются от стандартных:

```xml
<Reference Include="RevitAPI">
  <HintPath>ВАШ_ПУТЬ\Revit 2024\RevitAPI.dll</HintPath>
  <Private>False</Private>
</Reference>
<Reference Include="RevitAPIUI">
  <HintPath>ВАШ_ПУТЬ\Revit 2024\RevitAPIUI.dll</HintPath>
  <Private>False</Private>
</Reference>
```

## Шаг 2: Восстановление NuGet пакетов

### Способ 1: Через Visual Studio (рекомендуется)

1. Откройте решение `RevitAiAssistant.Addin.sln` в Visual Studio 2019 или новее
2. В меню выберите: **Tools** → **NuGet Package Manager** → **Package Manager Console**
3. Выполните команду:
   ```
   Update-Package -reinstall
   ```
   Или:
   ```
   Install-Package Newtonsoft.Json -Version 13.0.3
   ```

4. Альтернативно: **Правый клик на решении** → **Restore NuGet Packages**

### Способ 2: Через командную строку (если нет Visual Studio)

1. Установите [NuGet CLI](https://www.nuget.org/downloads)
2. Откройте командную строку в папке проекта
3. Выполните:
   ```cmd
   nuget restore
   ```

### Способ 3: Ручная установка (если NuGet не работает)

1. Скачайте [Newtonsoft.Json 13.0.3](https://www.nuget.org/packages/Newtonsoft.Json/13.0.3)
2. Распакуйте `.nupkg` файл (это ZIP архив)
3. Скопируйте `lib\net45\Newtonsoft.Json.dll` в папку `packages\Newtonsoft.Json.13.0.3\lib\net45\`

## Шаг 3: Сборка проекта

### В Visual Studio:

1. Откройте `RevitAiAssistant.Addin.csproj` или `.sln` файл
2. Выберите конфигурацию:
   - **Debug** - для отладки
   - **Release** - для финальной версии (рекомендуется)
3. Нажмите **Build** → **Build Solution** (или `Ctrl+Shift+B`)
4. Проверьте, что сборка прошла успешно
5. Скомпилированный DLL будет в папке:
   - `bin\Debug\RevitAiAssistant.Addin.dll` (Debug)
   - `bin\Release\RevitAiAssistant.Addin.dll` (Release)

### Через командную строку (MSBuild):

```cmd
msbuild RevitAiAssistant.Addin.csproj /p:Configuration=Release
```

## Шаг 4: Установка add-in в Revit

### Вариант A: Автоматическая установка (скрипт)

1. Используйте скрипт `install_addin.bat` (см. ниже)
2. Или выполните команды вручную (см. Вариант B)

### Вариант B: Ручная установка

#### 4.1. Найдите папку AddIns Revit

Стандартные пути:
- **Пользовательская папка**: `C:\Users\<ВашеИмя>\AppData\Roaming\Autodesk\Revit\Addins\2024\`
- **Системная папка**: `C:\ProgramData\Autodesk\Revit\Addins\2024\`

**Рекомендуется использовать пользовательскую папку** (первый вариант).

#### 4.2. Скопируйте файлы

Скопируйте следующие файлы в папку AddIns:

1. **RevitAiAssistant.Addin.dll** (из `bin\Release\` или `bin\Debug\`)
2. **RevitAiAssistant.Addin.addin** (из корня проекта)
3. **Newtonsoft.Json.dll** (из `packages\Newtonsoft.Json.13.0.3\lib\net45\`)
4. **config.json.example** (опционально, для справки)

#### 4.3. Обновите путь к DLL в .addin файле

Откройте `RevitAiAssistant.Addin.addin` в текстовом редакторе и проверьте путь к DLL:

**Если DLL в той же папке, что и .addin файл:**
```xml
<Assembly>RevitAiAssistant.Addin.dll</Assembly>
```

**Если DLL в другой папке (используйте абсолютный путь):**
```xml
<Assembly>C:\AddIns\RevitAiAssistant.Addin.dll</Assembly>
```

#### 4.4. Проверьте структуру папки AddIns

После копирования структура должна быть примерно такой:

```
C:\Users\<ВашеИмя>\AppData\Roaming\Autodesk\Revit\Addins\2024\
├── RevitAiAssistant.Addin.dll
├── RevitAiAssistant.Addin.addin
├── Newtonsoft.Json.dll
└── config.json (создайте, если используете файл конфигурации)
```

## Шаг 5: Запуск Revit

1. Закройте Revit, если он открыт
2. Запустите Revit 2024
3. Откройте или создайте проект
4. Перейдите на вкладку **Add-Ins** → **AI Assistant**
5. Нажмите кнопку **"Показать AI Assistant"**

## Устранение проблем

### Ошибка: "Не удалось загрузить сборку"

- Проверьте, что все DLL скопированы в папку AddIns
- Убедитесь, что путь в `.addin` файле правильный
- Проверьте, что версия .NET Framework 4.8 установлена

### Ошибка: "Не найден RevitAPI.dll"

- Проверьте пути в `.csproj` файле
- Убедитесь, что Revit 2024 установлен

### Ошибка: "Не найден Newtonsoft.Json"

- Восстановите NuGet пакеты
- Убедитесь, что `Newtonsoft.Json.dll` скопирован в папку AddIns

### Add-in не появляется в Revit

- Проверьте логи Revit: `%LOCALAPPDATA%\Autodesk\Revit\Autodesk Revit 2024\Journals\`
- Убедитесь, что `.addin` файл имеет правильный формат XML
- Проверьте, что файл не заблокирован антивирусом

## Проверка установки

После установки проверьте:

1. ✅ Вкладка "Add-Ins" появляется в Revit
2. ✅ Панель "AI Assistant" видна
3. ✅ Кнопка "Показать AI Assistant" работает
4. ✅ Dockable панель открывается
5. ✅ Можно ввести команду (даже если API ключ не настроен)


