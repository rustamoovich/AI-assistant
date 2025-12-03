using Autodesk.Revit.DB;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для создания базового дома
    /// </summary>
    public class CreateBasicHouseService
    {
        /// <summary>
        /// Создает базовый дом с заданными параметрами
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="widthM">Ширина дома в метрах</param>
        /// <param name="lengthM">Длина дома в метрах</param>
        /// <param name="rooms">Количество комнат</param>
        /// <returns>Результат создания</returns>
        public CreateBasicHouseResult Run(Document doc, double widthM, double lengthM, int rooms)
        {
            var result = new CreateBasicHouseResult();

            try
            {
                // Конвертируем метры в футы (Revit использует футы)
                double widthFt = UnitUtils.ConvertToInternalUnits(widthM, DisplayUnitType.DUT_METERS);
                double lengthFt = UnitUtils.ConvertToInternalUnits(lengthM, DisplayUnitType.DUT_METERS);
                double heightFt = UnitUtils.ConvertToInternalUnits(3.0, DisplayUnitType.DUT_METERS);

                // Получаем активный вид (план этажа)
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

                using (Transaction trans = new Transaction(doc, "Создание базового дома"))
                {
                    trans.Start();

                    // Получаем тип стены "Basic Wall" или первый доступный
                    FilteredElementCollector wallTypeCollector = new FilteredElementCollector(doc);
                    WallType wallType = wallTypeCollector
                        .OfClass(typeof(WallType))
                        .Cast<WallType>()
                        .FirstOrDefault(wt => wt.Kind == WallKind.Basic);

                    if (wallType == null)
                    {
                        result.Message = "Ошибка: не найден тип стены Basic Wall";
                        trans.RollBack();
                        return result;
                    }

                    // Создаем прямоугольный контур дома
                    XYZ origin = XYZ.Zero;
                    XYZ corner1 = new XYZ(origin.X, origin.Y, 0);
                    XYZ corner2 = new XYZ(origin.X + widthFt, origin.Y, 0);
                    XYZ corner3 = new XYZ(origin.X + widthFt, origin.Y + lengthFt, 0);
                    XYZ corner4 = new XYZ(origin.X, origin.Y + lengthFt, 0);

                    // Создаем стены
                    Line line1 = Line.CreateBound(corner1, corner2);
                    Line line2 = Line.CreateBound(corner2, corner3);
                    Line line3 = Line.CreateBound(corner3, corner4);
                    Line line4 = Line.CreateBound(corner4, corner1);

                    Wall wall1 = Wall.Create(doc, line1, wallType.Id, level.Id, heightFt, 0, false, false);
                    Wall wall2 = Wall.Create(doc, line2, wallType.Id, level.Id, heightFt, 0, false, false);
                    Wall wall3 = Wall.Create(doc, line3, wallType.Id, level.Id, heightFt, 0, false, false);
                    Wall wall4 = Wall.Create(doc, line4, wallType.Id, level.Id, heightFt, 0, false, false);

                    result.Message = $"Дом создан: {widthM}м x {lengthM}м, {rooms} комнат";
                    result.WallsCreated = 4;

                    trans.Commit();
                }
            }
            catch (System.Exception ex)
            {
                result.Message = $"Ошибка при создании дома: {ex.Message}";
            }

            return result;
        }
    }

    /// <summary>
    /// Результат создания базового дома
    /// </summary>
    public class CreateBasicHouseResult
    {
        public string Message { get; set; }
        public int WallsCreated { get; set; }
    }
}


