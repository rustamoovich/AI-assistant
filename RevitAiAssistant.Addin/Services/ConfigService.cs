using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Newtonsoft.Json;
using Autodesk.Revit.UI;

namespace RevitAiAssistant.Addin.Services
{
    /// <summary>
    /// Сервис для управления конфигурацией (API ключ и другие настройки)
    /// Поддерживает несколько источников: файл config.json, переменная окружения, диалог ввода
    /// </summary>
    public class ConfigService
    {
        private static readonly string ConfigFileName = "config.json";
        private static string _configFilePath;
        private ConfigData _configData;

        public ConfigService()
        {
            // Определяем путь к файлу конфигурации (в папке с DLL)
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            string assemblyDirectory = Path.GetDirectoryName(assemblyPath);
            _configFilePath = Path.Combine(assemblyDirectory, ConfigFileName);
        }

        /// <summary>
        /// Получает API ключ OpenAI из различных источников
        /// </summary>
        /// <param name="uiApp">UIApplication для отображения диалога (может быть null)</param>
        /// <returns>API ключ или null, если не найден</returns>
        public string GetOpenAiApiKey(UIApplication uiApp = null)
        {
            // 1. Пытаемся получить из переменной окружения (приоритет)
            string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            if (!string.IsNullOrEmpty(apiKey))
            {
                return apiKey;
            }

            // 2. Пытаемся загрузить из файла config.json
            try
            {
                LoadConfig();
                if (_configData != null && !string.IsNullOrEmpty(_configData.OpenAiApiKey))
                {
                    return _configData.OpenAiApiKey;
                }
            }
            catch
            {
                // Файл не найден или поврежден - это нормально
            }

            // 3. Если ключ не найден, показываем диалог для ввода
            if (uiApp != null)
            {
                apiKey = ShowApiKeyDialog(uiApp);
                if (!string.IsNullOrEmpty(apiKey))
                {
                    // Сохраняем в файл конфигурации
                    SaveApiKeyToConfig(apiKey);
                    return apiKey;
                }
            }

            return null;
        }

        /// <summary>
        /// Сохраняет API ключ в файл конфигурации
        /// </summary>
        public void SaveApiKey(string apiKey)
        {
            SaveApiKeyToConfig(apiKey);
        }

        /// <summary>
        /// Загружает конфигурацию из файла
        /// </summary>
        private void LoadConfig()
        {
            if (File.Exists(_configFilePath))
            {
                string json = File.ReadAllText(_configFilePath);
                _configData = JsonConvert.DeserializeObject<ConfigData>(json);
            }
            else
            {
                _configData = new ConfigData();
            }
        }

        /// <summary>
        /// Сохраняет API ключ в файл конфигурации
        /// </summary>
        private void SaveApiKeyToConfig(string apiKey)
        {
            try
            {
                if (_configData == null)
                {
                    _configData = new ConfigData();
                }

                _configData.OpenAiApiKey = apiKey;

                string json = JsonConvert.SerializeObject(_configData, Formatting.Indented);
                File.WriteAllText(_configFilePath, json);
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не прерываем выполнение
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения конфигурации: {ex.Message}");
            }
        }

        /// <summary>
        /// Показывает диалог для ввода API ключа
        /// </summary>
        private string ShowApiKeyDialog(UIApplication uiApp)
        {
            // Создаем простой WPF диалог
            var dialog = new Window
            {
                Title = "Настройка OpenAI API",
                Width = 500,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            var stackPanel = new StackPanel
            {
                Margin = new Thickness(15)
            };

            var label = new Label
            {
                Content = "Введите ваш OpenAI API ключ:",
                Margin = new Thickness(0, 0, 0, 10)
            };

            var textBox = new TextBox
            {
                Height = 30,
                Margin = new Thickness(0, 0, 0, 15),
                PasswordChar = '*', // Скрываем ввод для безопасности
                VerticalContentAlignment = VerticalAlignment.Center
            };

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            string result = null;

            var okButton = new Button
            {
                Content = "OK",
                Width = 80,
                Height = 30,
                Margin = new Thickness(0, 0, 10, 0),
                IsDefault = true
            };
            okButton.Click += (s, e) =>
            {
                result = textBox.Text;
                dialog.DialogResult = true;
                dialog.Close();
            };

            var cancelButton = new Button
            {
                Content = "Отмена",
                Width = 80,
                Height = 30,
                IsCancel = true
            };
            cancelButton.Click += (s, e) =>
            {
                dialog.DialogResult = false;
                dialog.Close();
            };

            var infoLabel = new Label
            {
                Content = "Ключ будет сохранен в файле config.json рядом с DLL",
                FontSize = 10,
                Foreground = new SolidColorBrush(Colors.Gray),
                Margin = new Thickness(0, 0, 0, 10)
            };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);

            stackPanel.Children.Add(label);
            stackPanel.Children.Add(infoLabel);
            stackPanel.Children.Add(textBox);
            stackPanel.Children.Add(buttonPanel);

            dialog.Content = stackPanel;
            textBox.Focus();

            // Показываем диалог модально
            bool? dialogResult = dialog.ShowDialog();

            return dialogResult == true ? result : null;
        }

        /// <summary>
        /// Класс для хранения данных конфигурации
        /// </summary>
        private class ConfigData
        {
            [JsonProperty("openai_api_key")]
            public string OpenAiApiKey { get; set; }
        }
    }
}

