namespace RevitAiAssistant.Addin.Models
{
    /// <summary>
    /// Результат выполнения очистки модели
    /// </summary>
    public class ModelCleanupResult
    {
        /// <summary>
        /// Количество удаленных видов
        /// </summary>
        public int DeletedViews { get; set; }

        /// <summary>
        /// Количество удаленных семейств
        /// </summary>
        public int DeletedFamilies { get; set; }
    }
}


