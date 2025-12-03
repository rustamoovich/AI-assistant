using Newtonsoft.Json.Linq;

namespace RevitAiAssistant.Addin.Models
{
    /// <summary>
    /// DTO для представления действия от OpenAI API
    /// </summary>
    public class RevitAction
    {
        /// <summary>
        /// Название действия (например, "room_renumber", "model_cleanup")
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// Параметры действия в формате JSON
        /// </summary>
        public JObject Params { get; set; }
    }
}


