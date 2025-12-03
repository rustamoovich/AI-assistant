using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для размещения окон
    /// </summary>
    public class PlaceWindowService
    {
        /// <summary>
        /// Размещает окно на стене
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="wallId">ID стены или "auto" для автоматического выбора</param>
        /// <param name="positionM">Позиция вдоль стены в метрах</param>
        /// <param name="sillHeightM">Высота подоконника в метрах</param>
        /// <param name="type">Тип окна</param>
        /// <returns>Результат размещения</returns>
        public PlaceWindowResult Run(Document doc, string wallId, double positionM, double sillHeightM, string type)
        {
            var result = new PlaceWindowResult();

            try
            {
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

                using (Transaction trans = new Transaction(doc, "Размещение окна"))
                {
                    trans.Start();

                    // Находим стену
                    Wall targetWall = null;
                    if (wallId == "auto")
                    {
                        // Находим первую доступную стену
                        FilteredElementCollector wallCollector = new FilteredElementCollector(doc);
                        targetWall = wallCollector
                            .OfClass(typeof(Wall))
                            .Cast<Wall>()
                            .FirstOrDefault();
                    }
                    else
                    {
                        if (int.TryParse(wallId, out int id))
                        {
                            targetWall = doc.GetElement(new ElementId(id)) as Wall;
                        }
                    }

                    if (targetWall == null)
                    {
                        result.Message = "Ошибка: не найдена стена для размещения окна";
                        trans.RollBack();
                        return result;
                    }

                    // Получаем тип окна
                    FilteredElementCollector windowTypeCollector = new FilteredElementCollector(doc);
                    FamilySymbol windowType = windowTypeCollector
                        .OfClass(typeof(FamilySymbol))
                        .Cast<FamilySymbol>()
                        .FirstOrDefault(wt => wt.Family.FamilyCategory?.Id.IntegerValue == (int)BuiltInCategory.OST_Windows &&
                                             (wt.Name.Contains(type) || type == "Window 1200x1200"));

                    if (windowType == null)
                    {
                        result.Message = $"Ошибка: не найден тип окна '{type}'";
                        trans.RollBack();
                        return result;
                    }

                    // Активируем тип окна, если он не активен
                    if (!windowType.IsActive)
                    {
                        windowType.Activate();
                    }

                    // Получаем кривую стены для определения позиции
                    LocationCurve wallCurve = targetWall.Location as LocationCurve;
                    if (wallCurve == null)
                    {
                        result.Message = "Ошибка: не удалось получить геометрию стены";
                        trans.RollBack();
                        return result;
                    }

                    Curve curve = wallCurve.Curve;
                    double positionFt = UnitUtils.ConvertToInternalUnits(positionM, DisplayUnitType.DUT_METERS);
                    double sillHeightFt = UnitUtils.ConvertToInternalUnits(sillHeightM, DisplayUnitType.DUT_METERS);
                    
                    // Вычисляем точку размещения вдоль кривой
                    XYZ pointOnWall = curve.Evaluate(0.5, true); // По умолчанию в середине
                    // Устанавливаем высоту подоконника
                    XYZ pointWithHeight = new XYZ(pointOnWall.X, pointOnWall.Y, level.Elevation + sillHeightFt);

                    // Пытаемся разместить окно
                    FamilyInstance window = doc.Create.NewFamilyInstance(pointWithHeight, windowType, targetWall, level, 
                        Autodesk.Revit.DB.Structure.StructuralType.NonStructural);

                    result.Message = $"Окно размещено на стене {targetWall.Id}, высота подоконника {sillHeightM}м";
                    result.WindowId = window.Id.ToString();

                    trans.Commit();
                }
            }
            catch (System.Exception ex)
            {
                result.Message = $"Ошибка при размещении окна: {ex.Message}";
            }

            return result;
        }
    }

    /// <summary>
    /// Результат размещения окна
    /// </summary>
    public class PlaceWindowResult
    {
        public string Message { get; set; }
        public string WindowId { get; set; }
    }
}


