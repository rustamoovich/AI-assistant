# Revit AI Assistant - Add-in для Autodesk Revit 2021/2024

AI Assistant - это add-in для Autodesk Revit (проверен на 2021 и 2024), который позволяет управлять Revit через естественный язык с помощью OpenAI API.

## Возможности

- **Интерактивный чат**: Dockable панель внутри Revit для общения с AI
- **Поддержка естественного языка**: Вводите команды на любом языке
- **Автоматическое выполнение действий**: AI преобразует ваши команды в действия Revit

### Поддерживаемые действия:

1. **room_renumber** - Перенумерация помещений
2. **model_cleanup** - Очистка модели от неиспользуемых элементов
3. **create_basic_house** - Создание базового дома
4. **create_wall** - Создание стены
5. **place_door** - Размещение двери
6. **place_window** - Размещение окна

## Требования

- Autodesk Revit 2021 или 2024
- .NET Framework 4.8
- OpenAI API ключ

## Установка

1. **Скопируйте .addin файл** в папку AddIns Revit:
   - Windows: `C:\Users\<Username>\AppData\Roaming\Autodesk\Revit\Addins\2024\`
   - Или: `C:\ProgramData\Autodesk\Revit\Addins\2024\`

2. **Скопируйте DLL** в ту же папку или в папку, указанную в .addin файле

3. **Настройте OpenAI API ключ** (выберите один из способов):

   **Способ 1: Файл config.json (рекомендуется)**
   - Создайте файл `config.json` в той же папке, где находится DLL
   - Скопируйте содержимое из `config.json.example` и вставьте ваш API ключ:
     ```json
     {
       "openai_api_key": "sk-your-api-key-here"
     }
     ```

   **Способ 2: Переменная окружения**
   ```powershell
   [System.Environment]::SetEnvironmentVariable('OPENAI_API_KEY', 'your-api-key-here', 'User')
   ```
   Или через GUI:
   - Откройте "Переменные среды" в Windows
   - Добавьте переменную `OPENAI_API_KEY` со значением вашего OpenAI API ключа

   **Способ 3: Диалог при первом запуске**
   - При первом использовании add-in покажет диалог для ввода API ключа
   - Ключ будет автоматически сохранен в файл `config.json`

   **Приоритет источников:**
   1. Переменная окружения `OPENAI_API_KEY` (наивысший приоритет)
   2. Файл `config.json` в папке с DLL
   3. Диалог ввода при первом использовании

4. **Перезапустите Revit**

## Использование

1. Запустите Revit (2021 или 2024)
2. Откройте проект
3. Перейдите на вкладку **Add-Ins** → **AI Assistant**
4. Нажмите кнопку **"Показать AI Assistant"**
5. В появившейся панели введите команду на любом языке, например:
   - "Перенумеруй все помещения начиная с 101"
   - "Удали неиспользуемые виды и семейства"
   - "Создай дом 6 на 4 метра с 2 комнатами"

## Структура проекта

```
RevitAiAssistant.Addin/
├── App/
│   └── App.cs                    # Точка входа, регистрация add-in
├── UI/
│   ├── ChatPane.xaml             # WPF интерфейс чата
│   └── ChatPane.xaml.cs          # Code-behind для чата
├── Services/
│   ├── OpenAiService.cs          # Сервис для работы с OpenAI API
│   ├── ConfigService.cs           # Сервис управления конфигурацией (API ключ)
│   └── ActionRouter.cs            # Роутер действий
├── Actions/
│   ├── RoomRenumberService.cs    # Перенумерация помещений
│   ├── ModelCleanupService.cs    # Очистка модели
│   ├── CreateBasicHouseService.cs # Создание дома
│   ├── CreateWallService.cs      # Создание стены
│   ├── PlaceDoorService.cs       # Размещение двери
│   └── PlaceWindowService.cs     # Размещение окна
├── Models/
│   ├── RevitAction.cs            # DTO для действий
│   ├── RoomRenumberResult.cs     # Результат перенумерации
│   └── ModelCleanupResult.cs     # Результат очистки
└── RevitAiAssistant.Addin.addin  # Файл регистрации add-in
```

## Настройка

### Изменение модели OpenAI

В файле `Services/OpenAiService.cs` можно изменить модель:
```csharp
model = "gpt-4o-mini", // Измените на нужную модель
```

### Добавление новых действий

1. Создайте новый сервис в папке `Actions/`
2. Добавьте обработку в `ActionRouter.cs`
3. Обновите системный промпт в `OpenAiService.cs`

## Разработка

### Сборка и установка

**📖 Подробные инструкции:** См. файл [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md)

**Быстрый старт:**

1. **Проверьте пути к Revit API:**
   - Запустите `check_revit_paths.bat` для проверки
   - При необходимости обновите пути в `RevitAiAssistant.Addin.csproj`

2. **Восстановите NuGet пакеты:**
   - В Visual Studio: Правый клик на решении → **Restore NuGet Packages**
   - Или через Package Manager Console: `Update-Package -reinstall`

3. **Соберите проект:**
   - В Visual Studio: **Build** → **Build Solution** (или `Ctrl+Shift+B`)
   - Выберите конфигурацию **Release** для финальной версии

4. **Установите add-in:**
   - **Автоматически:** Запустите `install_addin.bat`
   - **Вручную:** См. раздел "Установка" в BUILD_INSTRUCTIONS.md

### Отладка

1. Установите add-in в Revit
2. В Visual Studio: Debug → Attach to Process
3. Выберите процесс `Revit.exe`
4. Установите breakpoints и запустите отладку

## Примечания

- Все действия выполняются в транзакциях Revit
- Ошибки обрабатываются и отображаются пользователю
- API ключ можно хранить тремя способами (см. раздел "Установка"):
  - Переменная окружения `OPENAI_API_KEY` (наивысший приоритет)
  - Файл `config.json` в папке с DLL (рекомендуется)
  - Диалог ввода при первом использовании
- Для работы требуется активный документ Revit
- Файл `config.json` создается автоматически при вводе ключа через диалог

## Лицензия

Этот проект создан как MVP (Minimum Viable Product) для демонстрации концепции.

## Поддержка

При возникновении проблем проверьте:
1. Правильность установки .addin файла
2. Наличие API ключа (переменная окружения, config.json или ввод через диалог)
3. Корректность формата файла config.json (должен быть валидный JSON)
4. Логи Revit (если доступны)
5. Корректность путей к DLL в .csproj файле

**Полезные скрипты:**
- `check_revit_paths.bat` - проверка путей к Revit API DLL
- `install_addin.bat` - автоматическая установка add-in

