using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Views;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для очистки модели от неиспользуемых элементов
    /// </summary>
    public class ModelCleanupService
    {
        /// <summary>
        /// Выполняет очистку модели
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="deleteUnusedViews">Удалять неиспользуемые виды</param>
        /// <param name="deleteUnusedFamilies">Удалять неиспользуемые семейства</param>
        /// <returns>Результат очистки</returns>
        public ModelCleanupResult Run(Document doc, bool deleteUnusedViews, bool deleteUnusedFamilies)
        {
            var result = new ModelCleanupResult();

            List<ElementId> elementsToDelete = new List<ElementId>();

            // Поиск неиспользуемых видов
            if (deleteUnusedViews)
            {
                var unusedViews = GetUnusedViews(doc);
                elementsToDelete.AddRange(unusedViews);
                result.DeletedViews = unusedViews.Count;
            }

            // Поиск неиспользуемых семейств
            if (deleteUnusedFamilies)
            {
                var unusedFamilies = GetUnusedFamilies(doc);
                elementsToDelete.AddRange(unusedFamilies);
                result.DeletedFamilies = unusedFamilies.Count;
            }

            // Удаляем найденные элементы в транзакции
            if (elementsToDelete.Count > 0)
            {
                using (Transaction trans = new Transaction(doc, "Очистка модели"))
                {
                    trans.Start();

                    // Удаляем элементы (сначала семейства, потом виды)
                    ICollection<ElementId> deletedIds = doc.Delete(elementsToDelete);

                    trans.Commit();
                }
            }

            return result;
        }

        /// <summary>
        /// Получает список неиспользуемых видов
        /// </summary>
        private List<ElementId> GetUnusedViews(Document doc)
        {
            List<ElementId> unusedViews = new List<ElementId>();

            // Получаем все виды
            FilteredElementCollector viewCollector = new FilteredElementCollector(doc);
            ICollection<View> allViews = viewCollector.OfClass(typeof(View)).Cast<View>().ToList();

            // Получаем все листы
            FilteredElementCollector sheetCollector = new FilteredElementCollector(doc);
            ICollection<ViewSheet> sheets = sheetCollector.OfClass(typeof(ViewSheet)).Cast<ViewSheet>().ToList();

            // Собираем ID видов, которые размещены на листах
            HashSet<ElementId> viewsOnSheets = new HashSet<ElementId>();
            foreach (ViewSheet sheet in sheets)
            {
                foreach (ElementId viewportId in sheet.GetAllViewports())
                {
                    Viewport viewport = doc.GetElement(viewportId) as Viewport;
                    if (viewport != null)
                    {
                        viewsOnSheets.Add(viewport.ViewId);
                    }
                }
            }

            // Находим виды, которые не на листах и не являются шаблонами
            foreach (View view in allViews)
            {
                // Пропускаем системные виды и шаблоны
                if (view.IsTemplate || view.ViewType == ViewType.ProjectBrowser || view.ViewType == ViewType.SystemBrowser)
                {
                    continue;
                }

                // Если вид не на листе, считаем его неиспользуемым
                if (!viewsOnSheets.Contains(view.Id))
                {
                    // Дополнительная проверка: пропускаем важные виды (планы этажей, разрезы и т.д.)
                    if (view.ViewType == ViewType.FloorPlan || 
                        view.ViewType == ViewType.CeilingPlan ||
                        view.ViewType == ViewType.ThreeD ||
                        view.ViewType == ViewType.Section ||
                        view.ViewType == ViewType.Elevation)
                    {
                        // Эти виды оставляем, даже если они не на листах
                        continue;
                    }

                    unusedViews.Add(view.Id);
                }
            }

            return unusedViews;
        }

        /// <summary>
        /// Получает список неиспользуемых семейств
        /// </summary>
        private List<ElementId> GetUnusedFamilies(Document doc)
        {
            List<ElementId> unusedFamilies = new List<ElementId>();

            // Получаем все семейства
            FilteredElementCollector familyCollector = new FilteredElementCollector(doc);
            ICollection<Family> allFamilies = familyCollector.OfClass(typeof(Family)).ToElements().Cast<Family>().ToList();

            // Получаем все экземпляры семейств в проекте
            FilteredElementCollector instanceCollector = new FilteredElementCollector(doc);
            ICollection<Element> allInstances = instanceCollector.WhereElementIsNotElementType().ToElements();

            // Собираем ID семейств, которые используются
            HashSet<ElementId> usedFamilyIds = new HashSet<ElementId>();
            foreach (Element instance in allInstances)
            {
                ElementType type = doc.GetElement(instance.GetTypeId()) as ElementType;
                if (type != null)
                {
                    FamilySymbol symbol = type as FamilySymbol;
                    if (symbol != null)
                    {
                        usedFamilyIds.Add(symbol.Family.Id);
                    }
                }
            }

            // Находим семейства, которые не используются
            foreach (Family family in allFamilies)
            {
                // Пропускаем системные семейства
                if (family.IsInPlace)
                {
                    continue;
                }

                if (!usedFamilyIds.Contains(family.Id))
                {
                    unusedFamilies.Add(family.Id);
                }
            }

            return unusedFamilies;
        }
    }
}


