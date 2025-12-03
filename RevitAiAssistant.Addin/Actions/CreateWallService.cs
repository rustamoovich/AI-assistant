using System.Linq;
using Autodesk.Revit.DB;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для создания стены
    /// </summary>
    public class CreateWallService
    {
        /// <summary>
        /// Создает стену с заданными параметрами
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="startX">X координата начала в метрах</param>
        /// <param name="startY">Y координата начала в метрах</param>
        /// <param name="endX">X координата конца в метрах</param>
        /// <param name="endY">Y координата конца в метрах</param>
        /// <param name="heightM">Высота стены в метрах</param>
        /// <param name="thicknessM">Толщина стены в метрах</param>
        /// <param name="type">Тип стены</param>
        /// <returns>Результат создания</returns>
        public CreateWallResult Run(Document doc, double startX, double startY, double endX, double endY, 
            double heightM, double thicknessM, string type)
        {
            var result = new CreateWallResult();

            try
            {
                // Конвертируем метры в футы
                double startXft = UnitUtils.ConvertToInternalUnits(startX, DisplayUnitType.DUT_METERS);
                double startYft = UnitUtils.ConvertToInternalUnits(startY, DisplayUnitType.DUT_METERS);
                double endXft = UnitUtils.ConvertToInternalUnits(endX, DisplayUnitType.DUT_METERS);
                double endYft = UnitUtils.ConvertToInternalUnits(endY, DisplayUnitType.DUT_METERS);
                double heightFt = UnitUtils.ConvertToInternalUnits(heightM, DisplayUnitType.DUT_METERS);

                // Получаем активный вид
                View activeView = doc.ActiveView;
                if (activeView == null || !(activeView is ViewPlan))
                {
                    result.Message = "Ошибка: активный вид должен быть планом этажа";
                    return result;
                }

                Level level = (activeView as ViewPlan)?.GenLevel;
                if (level == null)
                {
                    result.Message = "Ошибка: не удалось определить уровень";
                    return result;
                }

                using (Transaction trans = new Transaction(doc, "Создание стены"))
                {
                    trans.Start();

                    // Получаем тип стены
                    FilteredElementCollector wallTypeCollector = new FilteredElementCollector(doc);
                    WallType wallType = wallTypeCollector
                        .OfClass(typeof(WallType))
                        .Cast<WallType>()
                        .FirstOrDefault(wt => wt.Name.Contains(type) || wt.Kind == WallKind.Basic);

                    if (wallType == null)
                    {
                        result.Message = $"Ошибка: не найден тип стены '{type}'";
                        trans.RollBack();
                        return result;
                    }

                    // Создаем линию для стены
                    XYZ start = new XYZ(startXft, startYft, 0);
                    XYZ end = new XYZ(endXft, endYft, 0);
                    Line line = Line.CreateBound(start, end);

                    // Создаем стену
                    Wall wall = Wall.Create(doc, line, wallType.Id, level.Id, heightFt, 0, false, false);

                    result.Message = $"Стена создана: от ({startX}, {startY}) до ({endX}, {endY}), высота {heightM}м";
                    result.WallId = wall.Id.ToString();

                    trans.Commit();
                }
            }
            catch (System.Exception ex)
            {
                result.Message = $"Ошибка при создании стены: {ex.Message}";
            }

            return result;
        }
    }

    /// <summary>
    /// Результат создания стены
    /// </summary>
    public class CreateWallResult
    {
        public string Message { get; set; }
        public string WallId { get; set; }
    }
}


