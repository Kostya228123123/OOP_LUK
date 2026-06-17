using System.Collections.Generic;

namespace HotelApp
{
    public class Hotel
    {
        private List<Room> rooms = new List<Room>();

        public Hotel(int numberOfRooms = 20)
        {
            for (int i = 1; i <= numberOfRooms; i++)
            {
                string type = (i % 5 == 0) ? "Люкс" : (i % 3 == 0) ? "Напівлюкс" : "Стандарт";
                decimal price = type == "Люкс" ? 1500 : type == "Напівлюкс" ? 900 : 600;
                rooms.Add(new Room(i, type, price));
            }
        }

        public List<Room> GetAllRooms() => rooms;

        public List<Room> GetFreeRooms() => rooms.Where(r => !r.IsOccupied).ToList();

        public List<Room> GetOccupiedRooms() => rooms.Where(r => r.IsOccupied).ToList();

        public List<Room> GetRoomsByType(string type)
        {
            if (type == "Всі") return rooms;
            return rooms.Where(r => r.RoomType == type).ToList();
        }
    }
}