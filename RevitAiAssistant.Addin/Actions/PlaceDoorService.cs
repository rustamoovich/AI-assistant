using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для размещения дверей
    /// </summary>
    public class PlaceDoorService
    {
        /// <summary>
        /// Размещает дверь на стене
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="wallId">ID стены или "auto" для автоматического выбора</param>
        /// <param name="positionM">Позиция вдоль стены в метрах</param>
        /// <param name="type">Тип двери</param>
        /// <returns>Результат размещения</returns>
        public PlaceDoorResult Run(Document doc, string wallId, double positionM, string type)
        {
            var result = new PlaceDoorResult();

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

                using (Transaction trans = new Transaction(doc, "Размещение двери"))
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
                        result.Message = "Ошибка: не найдена стена для размещения двери";
                        trans.RollBack();
                        return result;
                    }

                    // Получаем тип двери
                    FilteredElementCollector doorTypeCollector = new FilteredElementCollector(doc);
                    FamilySymbol doorType = doorTypeCollector
                        .OfClass(typeof(FamilySymbol))
                        .Cast<FamilySymbol>()
                        .FirstOrDefault(dt => dt.Family.FamilyCategory?.Id.IntegerValue == (int)BuiltInCategory.OST_Doors &&
                                             (dt.Name.Contains(type) || type == "Exterior Door"));

                    if (doorType == null)
                    {
                        result.Message = $"Ошибка: не найден тип двери '{type}'";
                        trans.RollBack();
                        return result;
                    }

                    // Активируем тип двери, если он не активен
                    if (!doorType.IsActive)
                    {
                        doorType.Activate();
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
                    
                    // Вычисляем точку размещения вдоль кривой
                    XYZ pointOnWall = curve.Evaluate(0.5, true); // По умолчанию в середине

                    // Пытаемся разместить дверь
                    FamilyInstance door = doc.Create.NewFamilyInstance(pointOnWall, doorType, targetWall, level, 
                        Autodesk.Revit.DB.Structure.StructuralType.NonStructural);

                    result.Message = $"Дверь размещена на стене {targetWall.Id}";
                    result.DoorId = door.Id.ToString();

                    trans.Commit();
                }
            }
            catch (System.Exception ex)
            {
                result.Message = $"Ошибка при размещении двери: {ex.Message}";
            }

            return result;
        }
    }

    /// <summary>
    /// Результат размещения двери
    /// </summary>
    public class PlaceDoorResult
    {
        public string Message { get; set; }
        public string DoorId { get; set; }
    }
}


