using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RevitAiAssistant.Addin.Models;
using Autodesk.Revit.UI;

namespace RevitAiAssistant.Addin.Services
{
    /// <summary>
    /// Сервис для взаимодействия с OpenAI API
    /// </summary>
    public class OpenAiService
    {
        private readonly HttpClient _httpClient;
        private readonly ConfigService _configService;
        private const string ApiBaseUrl = "https://api.openai.com/v1/chat/completions";

        public OpenAiService()
        {
            _httpClient = new HttpClient();
            _configService = new ConfigService();
        }

        /// <summary>
        /// Получает действие от OpenAI на основе пользовательского запроса
        /// </summary>
        /// <param name="userPrompt">Текст запроса пользователя</param>
        /// <param name="appContext">Контекст приложения (например, "Revit")</param>
        /// <param name="uiApp">UIApplication для отображения диалога ввода ключа (опционально)</param>
        /// <returns>Объект RevitAction с действием и параметрами</returns>
        public async Task<RevitAction> GetActionAsync(string userPrompt, string appContext, UIApplication uiApp = null)
        {
            try
            {
                // Получаем API ключ из различных источников (переменная окружения, config.json, диалог)
                string apiKey = _configService.GetOpenAiApiKey(uiApp);
                if (string.IsNullOrEmpty(apiKey))
                {
                    throw new Exception("OpenAI API ключ не найден. Пожалуйста, установите переменную окружения OPENAI_API_KEY или введите ключ в диалоге.");
                }

                // Системный промпт, который объясняет модель, что она должна возвращать только JSON
                string systemPrompt = @"Вы - AI ассистент внутри Autodesk Revit. Пользователь пишет команды свободным текстом на любом языке.

Вы должны ВСЕГДА отвечать ТОЛЬКО одним JSON объектом, без дополнительного текста.

Доступные действия:
- create_basic_house: создание базового дома
  Параметры: { ""width_m"": число, ""length_m"": число, ""rooms"": число }

- create_wall: создание стены
  Параметры: { ""start"": [x, y], ""end"": [x, y], ""height_m"": число, ""thickness_m"": число, ""type"": ""строка"" }

- place_door: размещение двери
  Параметры: { ""wall_id"": ""auto"" или ID, ""position_m"": число, ""type"": ""строка"" }

- place_window: размещение окна
  Параметры: { ""wall_id"": ""auto"" или ID, ""position_m"": число, ""sill_height_m"": число, ""type"": ""строка"" }

- room_renumber: перенумерация помещений
  Параметры: { ""startNumber"": число, ""prefix"": ""строка"", ""byLevel"": true/false }

- model_cleanup: очистка модели
  Параметры: { ""deleteUnusedViews"": true/false, ""deleteUnusedFamilies"": true/false }

Пример ответа:
{
  ""action"": ""room_renumber"",
  ""params"": {
    ""startNumber"": 101,
    ""prefix"": """",
    ""byLevel"": true
  }
}";

                // Формируем запрос к OpenAI API
                var requestBody = new
                {
                    model = "gpt-4o-mini", // Можно изменить на другую модель
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userPrompt }
                    },
                    temperature = 0.3,
                    max_tokens = 500
                };

                string jsonBody = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                // Добавляем заголовок авторизации
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                // Отправляем запрос
                HttpResponseMessage response = await _httpClient.PostAsync(ApiBaseUrl, content);
                response.EnsureSuccessStatusCode();

                string responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<OpenAiResponse>(responseContent);

                if (apiResponse?.Choices == null || apiResponse.Choices.Length == 0)
                {
                    throw new Exception("OpenAI API вернул пустой ответ");
                }

                string assistantMessage = apiResponse.Choices[0].Message.Content.Trim();

                // Пытаемся извлечь JSON из ответа (на случай, если модель добавила markdown код)
                if (assistantMessage.StartsWith("```json"))
                {
                    int startIndex = assistantMessage.IndexOf('{');
                    int endIndex = assistantMessage.LastIndexOf('}');
                    if (startIndex >= 0 && endIndex > startIndex)
                    {
                        assistantMessage = assistantMessage.Substring(startIndex, endIndex - startIndex + 1);
                    }
                }
                else if (assistantMessage.StartsWith("```"))
                {
                    int startIndex = assistantMessage.IndexOf('{');
                    int endIndex = assistantMessage.LastIndexOf('}');
                    if (startIndex >= 0 && endIndex > startIndex)
                    {
                        assistantMessage = assistantMessage.Substring(startIndex, endIndex - startIndex + 1);
                    }
                }

                // Десериализуем JSON в RevitAction
                var action = JsonConvert.DeserializeObject<RevitAction>(assistantMessage);
                if (action == null)
                {
                    throw new Exception("Не удалось десериализовать ответ OpenAI в RevitAction");
                }

                return action;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка OpenAI", $"Ошибка при обращении к OpenAI API: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Вспомогательный класс для десериализации ответа OpenAI
        /// </summary>
        private class OpenAiResponse
        {
            [JsonProperty("choices")]
            public Choice[] Choices { get; set; }
        }

        private class Choice
        {
            [JsonProperty("message")]
            public Message Message { get; set; }
        }

        private class Message
        {
            [JsonProperty("content")]
            public string Content { get; set; }
        }
    }
}

