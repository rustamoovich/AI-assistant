using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitAiAssistant.Addin.Models;
using RevitAiAssistant.Addin.Services;

namespace RevitAiAssistant.Addin.UI
{
    /// <summary>
    /// Code-behind для ChatPane - панели чата AI Assistant
    /// </summary>
    public partial class ChatPane : UserControl, IDockablePaneProvider
    {
        private readonly OpenAiService _openAiService;
        private readonly ActionRouter _actionRouter;
        private readonly List<string> _chatHistory;
        private UIApplication _uiApplication;

        public ChatPane()
        {
            InitializeComponent();
            _openAiService = new OpenAiService();
            _actionRouter = new ActionRouter();
            _chatHistory = new List<string>();

            // Добавляем приветственное сообщение
            AddMessageToChat("AI Assistant", "Добро пожаловать в AI Assistant для Revit! Введите команду на любом языке.", Colors.LightBlue);
            AddMessageToChat("AI Assistant", "Примечание: API ключ можно установить через переменную окружения OPENAI_API_KEY или файл config.json", Colors.LightYellow);
        }

        /// <summary>
        /// Устанавливает UIApplication для доступа к документу Revit
        /// </summary>
        public void SetUIApplication(UIApplication uiApp)
        {
            _uiApplication = uiApp;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отправить"
        /// </summary>
        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        /// <summary>
        /// Обработчик нажатия клавиши Enter в поле ввода
        /// </summary>
        private async void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                await SendMessageAsync();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Отправляет сообщение пользователя и обрабатывает ответ
        /// </summary>
        private async Task SendMessageAsync()
        {
            string userInput = InputTextBox.Text?.Trim();
            if (string.IsNullOrEmpty(userInput))
            {
                return;
            }

            // Очищаем поле ввода
            InputTextBox.Text = string.Empty;
            InputTextBox.IsEnabled = false;
            SendButton.IsEnabled = false;

            try
            {
                // Добавляем сообщение пользователя в историю
                AddMessageToChat("Пользователь", userInput, Colors.LightGray);

                // Получаем текущий документ Revit
                if (_uiApplication == null)
                {
                    AddMessageToChat("Ошибка", "UIApplication не инициализирован. Перезапустите Revit.", Colors.LightCoral);
                    return;
                }

                Document doc = _uiApplication.ActiveUIDocument?.Document;
                if (doc == null)
                {
                    AddMessageToChat("Ошибка", "Не удалось получить активный документ Revit. Убедитесь, что открыт проект.", Colors.LightCoral);
                    return;
                }

                // Показываем индикатор загрузки
                AddMessageToChat("AI Assistant", "Обработка запроса...", Colors.LightYellow);

                // Вызываем OpenAI API (передаем UIApplication для возможного диалога ввода ключа)
                RevitAction action = await _openAiService.GetActionAsync(userInput, "Revit", _uiApplication);

                if (action != null)
                {
                    // Выполняем действие через роутер
                    string result = _actionRouter.Route(doc, action);

                    // Добавляем результат в чат
                    AddMessageToChat("Результат", result, Colors.LightGreen);
                }
                else
                {
                    AddMessageToChat("Ошибка", "Не удалось получить действие от OpenAI.", Colors.LightCoral);
                }
            }
            catch (Exception ex)
            {
                AddMessageToChat("Ошибка", $"Произошла ошибка: {ex.Message}", Colors.LightCoral);
            }
            finally
            {
                InputTextBox.IsEnabled = true;
                SendButton.IsEnabled = true;
                InputTextBox.Focus();
            }
        }

        /// <summary>
        /// Добавляет сообщение в историю чата
        /// </summary>
        private void AddMessageToChat(string sender, string message, Color backgroundColor)
        {
            // Создаем TextBlock для сообщения
            TextBlock messageBlock = new TextBlock
            {
                Text = $"{sender}: {message}",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 2),
                Padding = new Thickness(5),
                Background = new SolidColorBrush(backgroundColor),
                Foreground = new SolidColorBrush(Colors.Black)
            };

            // Добавляем в панель
            ChatHistoryPanel.Children.Add(messageBlock);

            // Прокручиваем вниз
            ChatScrollViewer.ScrollToEnd();

            // Сохраняем в историю
            _chatHistory.Add($"{sender}: {message}");
        }

        /// <summary>
        /// Реализация IDockablePaneProvider (не используется, но может быть полезно)
        /// </summary>
        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElement = this;
            data.InitialState = new DockablePaneState
            {
                DockPosition = DockPosition.Tabbed,
                TabBehind = DockablePanes.BuiltInDockablePanes.ProjectBrowser
            };
        }
    }
}

