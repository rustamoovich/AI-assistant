using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitAiAssistant.Addin.UI;

namespace RevitAiAssistant.Addin.App
{
    /// <summary>
    /// Главный класс приложения - точка входа в Revit add-in
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class App : IExternalApplication
    {
        // ID для dockable панели (должен быть уникальным GUID)
        private static readonly Guid DockablePaneGuid = new Guid("A1B2C3D4-E5F6-4A5B-8C9D-0E1F2A3B4C5D");
        private static DockablePaneId _paneId;
        private static ChatPane _chatPane;
        private static UIControlledApplication _uiControlledApp;

        /// <summary>
        /// Вызывается при запуске Revit
        /// </summary>
        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                // Сохраняем ссылку на UIControlledApplication
                _uiControlledApp = application;
                
                // Регистрируем dockable панель
                _paneId = new DockablePaneId(DockablePaneGuid);
                _chatPane = new ChatPane();
                
                application.RegisterDockablePane(_paneId, "AI Assistant", _chatPane);

                // Создаем Ribbon панель и кнопку
                CreateRibbonPanel(application);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка запуска", $"Ошибка при запуске AI Assistant: {ex.Message}");
                return Result.Failed;
            }
        }

        /// <summary>
        /// Вызывается при закрытии Revit
        /// </summary>
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        /// <summary>
        /// Создает Ribbon панель с кнопкой для показа dockable панели
        /// </summary>
        private void CreateRibbonPanel(UIControlledApplication application)
        {
            // Создаем вкладку "Add-Ins"
            string tabName = "Add-Ins";
            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch
            {
                // Вкладка уже существует
            }

            // Создаем панель "AI Assistant"
            RibbonPanel panel = application.CreateRibbonPanel(tabName, "AI Assistant");

            // Создаем кнопку
            PushButtonData buttonData = new PushButtonData(
                "ShowAIAssistant",
                "Показать AI\nAssistant",
                Assembly.GetExecutingAssembly().Location,
                typeof(ShowChatPaneCommand).FullName
            );

            // Устанавливаем описание
            buttonData.LongDescription = "Открывает панель AI Assistant для взаимодействия с Revit через естественный язык";

            // Пытаемся загрузить иконку (если есть)
            try
            {
                string iconPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "icon.png");
                if (File.Exists(iconPath))
                {
                    buttonData.Image = new BitmapImage(new Uri(iconPath));
                }
            }
            catch
            {
                // Иконка не найдена, используем стандартную
            }

            // Добавляем кнопку на панель
            PushButton button = panel.AddItem(buttonData) as PushButton;
        }

        /// <summary>
        /// Команда для показа dockable панели
        /// </summary>
        [Transaction(TransactionMode.Manual)]
        public class ShowChatPaneCommand : IExternalCommand
        {
            public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
            {
                try
                {
                    // Устанавливаем UIApplication в ChatPane при первом вызове команды
                    if (_chatPane != null)
                    {
                        _chatPane.SetUIApplication(commandData.Application);
                    }

                    DockablePane pane = commandData.Application.GetDockablePane(_paneId);
                    if (pane != null)
                    {
                        if (!pane.IsShown())
                        {
                            pane.Show();
                        }
                    }
                    return Result.Succeeded;
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                    return Result.Failed;
                }
            }
        }
    }
}

