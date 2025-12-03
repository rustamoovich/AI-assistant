using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Actions
{
    /// <summary>
    /// Сервис для перенумерации помещений в Revit
    /// </summary>
    public class RoomRenumberService
    {
        /// <summary>
        /// Выполняет перенумерацию помещений
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="startNumber">Начальный номер для нумерации</param>
        /// <param name="prefix">Префикс для номеров (например, "A" для A101, A102...)</param>
        /// <param name="byLevel">Если true, сортировка по уровням</param>
        /// <returns>Результат перенумерации</returns>
        public RoomRenumberResult Run(Document doc, int startNumber, string prefix, bool byLevel)
        {
            var result = new RoomRenumberResult();

            // Получаем все помещения в активном виде или во всем проекте
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ICollection<Room> rooms = collector.OfClass(typeof(SpatialElement))
                .Cast<SpatialElement>()
                .Where(r => r is Room)
                .Cast<Room>()
                .ToList();

            if (rooms.Count == 0)
            {
                return result;
            }

            // Сортируем помещения
            List<Room> sortedRooms;
            if (byLevel)
            {
                // Сортируем по уровню, затем по X координате
                sortedRooms = rooms
                    .OrderBy(r => r.Level?.Elevation ?? 0)
                    .ThenBy(r => GetRoomLocationX(r))
                    .ToList();
            }
            else
            {
                // Сортируем только по X координате
                sortedRooms = rooms
                    .OrderBy(r => GetRoomLocationX(r))
                    .ToList();
            }

            // Открываем транзакцию
            using (Transaction trans = new Transaction(doc, "Перенумерация помещений"))
            {
                trans.Start();

                int currentNumber = startNumber;
                foreach (Room room in sortedRooms)
                {
                    // Получаем параметр "Number"
                    Parameter numberParam = room.get_Parameter(BuiltInParameter.ROOM_NUMBER);
                    if (numberParam != null && !numberParam.IsReadOnly)
                    {
                        // Формируем новый номер: префикс + число
                        string newNumber = prefix + currentNumber.ToString();
                        numberParam.Set(newNumber);
                        currentNumber++;
                    }
                }

                trans.Commit();
            }

            result.Count = sortedRooms.Count;
            return result;
        }

        /// <summary>
        /// Получает X координату местоположения помещения
        /// </summary>
        private double GetRoomLocationX(Room room)
        {
            LocationPoint location = room.Location as LocationPoint;
            if (location != null)
            {
                return location.Point.X;
            }

            // Если LocationPoint недоступен, пытаемся получить из границ
            BoundingBoxXYZ bbox = room.get_BoundingBox(null);
            if (bbox != null)
            {
                return bbox.Min.X;
            }

            return 0;
        }
    }
}


