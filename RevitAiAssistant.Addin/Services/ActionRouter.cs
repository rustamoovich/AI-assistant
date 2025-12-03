using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitAiAssistant.Addin.Actions;
using RevitAiAssistant.Addin.Models;

namespace RevitAiAssistant.Addin.Services
{
    /// <summary>
    /// Роутер для маршрутизации действий к соответствующим обработчикам
    /// </summary>
    public class ActionRouter
    {
        private readonly RoomRenumberService _roomRenumberService;
        private readonly ModelCleanupService _modelCleanupService;
        private readonly CreateBasicHouseService _createBasicHouseService;
        private readonly CreateWallService _createWallService;
        private readonly PlaceDoorService _placeDoorService;
        private readonly PlaceWindowService _placeWindowService;

        public ActionRouter()
        {
            _roomRenumberService = new RoomRenumberService();
            _modelCleanupService = new ModelCleanupService();
            _createBasicHouseService = new CreateBasicHouseService();
            _createWallService = new CreateWallService();
            _placeDoorService = new PlaceDoorService();
            _placeWindowService = new PlaceWindowService();
        }

        /// <summary>
        /// Маршрутизирует действие к соответствующему обработчику
        /// </summary>
        /// <param name="doc">Текущий документ Revit</param>
        /// <param name="action">Действие для выполнения</param>
        /// <returns>Результат выполнения действия в виде строки</returns>
        public string Route(Document doc, RevitAction action)
        {
            if (doc == null)
            {
                throw new ArgumentNullException(nameof(doc));
            }

            if (action == null || string.IsNullOrEmpty(action.Action))
            {
                throw new ArgumentException("Действие не может быть пустым", nameof(action));
            }

            try
            {
                switch (action.Action.ToLower())
                {
                    case "room_renumber":
                        return HandleRoomRenumber(doc, action);

                    case "model_cleanup":
                        return HandleModelCleanup(doc, action);

                    case "create_basic_house":
                        return HandleCreateBasicHouse(doc, action);

                    case "create_wall":
                        return HandleCreateWall(doc, action);

                    case "place_door":
                        return HandlePlaceDoor(doc, action);

                    case "place_window":
                        return HandlePlaceWindow(doc, action);

                    default:
                        string message = $"Неизвестное действие: {action.Action}";
                        TaskDialog.Show("Ошибка маршрутизации", message);
                        return message;
                }
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при выполнении действия {action.Action}: {ex.Message}";
                TaskDialog.Show("Ошибка выполнения", errorMessage);
                return errorMessage;
            }
        }

        private string HandleRoomRenumber(Document doc, RevitAction action)
        {
            int startNumber = action.Params["startNumber"]?.ToObject<int>() ?? 101;
            string prefix = action.Params["prefix"]?.ToObject<string>() ?? "";
            bool byLevel = action.Params["byLevel"]?.ToObject<bool>() ?? true;

            var result = _roomRenumberService.Run(doc, startNumber, prefix, byLevel);
            return $"Помещения перенумерованы: {result.Count}";
        }

        private string HandleModelCleanup(Document doc, RevitAction action)
        {
            bool deleteUnusedViews = action.Params["deleteUnusedViews"]?.ToObject<bool>() ?? false;
            bool deleteUnusedFamilies = action.Params["deleteUnusedFamilies"]?.ToObject<bool>() ?? false;

            var result = _modelCleanupService.Run(doc, deleteUnusedViews, deleteUnusedFamilies);
            return $"Очистка завершена. Удалено видов: {result.DeletedViews}, семейств: {result.DeletedFamilies}";
        }

        private string HandleCreateBasicHouse(Document doc, RevitAction action)
        {
            double widthM = action.Params["width_m"]?.ToObject<double>() ?? 6.0;
            double lengthM = action.Params["length_m"]?.ToObject<double>() ?? 4.0;
            int rooms = action.Params["rooms"]?.ToObject<int>() ?? 2;

            var result = _createBasicHouseService.Run(doc, widthM, lengthM, rooms);
            return $"Базовый дом создан: {result.Message}";
        }

        private string HandleCreateWall(Document doc, RevitAction action)
        {
            var startArray = action.Params["start"]?.ToObject<double[]>();
            var endArray = action.Params["end"]?.ToObject<double[]>();
            double heightM = action.Params["height_m"]?.ToObject<double>() ?? 3.0;
            double thicknessM = action.Params["thickness_m"]?.ToObject<double>() ?? 0.2;
            string type = action.Params["type"]?.ToObject<string>() ?? "Basic Wall";

            if (startArray == null || startArray.Length < 2 || endArray == null || endArray.Length < 2)
            {
                return "Ошибка: некорректные координаты для стены";
            }

            var result = _createWallService.Run(doc, startArray[0], startArray[1], endArray[0], endArray[1], heightM, thicknessM, type);
            return $"Стена создана: {result.Message}";
        }

        private string HandlePlaceDoor(Document doc, RevitAction action)
        {
            string wallId = action.Params["wall_id"]?.ToObject<string>() ?? "auto";
            double positionM = action.Params["position_m"]?.ToObject<double>() ?? 1.0;
            string type = action.Params["type"]?.ToObject<string>() ?? "Exterior Door";

            var result = _placeDoorService.Run(doc, wallId, positionM, type);
            return $"Дверь размещена: {result.Message}";
        }

        private string HandlePlaceWindow(Document doc, RevitAction action)
        {
            string wallId = action.Params["wall_id"]?.ToObject<string>() ?? "auto";
            double positionM = action.Params["position_m"]?.ToObject<double>() ?? 2.0;
            double sillHeightM = action.Params["sill_height_m"]?.ToObject<double>() ?? 0.9;
            string type = action.Params["type"]?.ToObject<string>() ?? "Window 1200x1200";

            var result = _placeWindowService.Run(doc, wallId, positionM, sillHeightM, type);
            return $"Окно размещено: {result.Message}";
        }
    }
}


