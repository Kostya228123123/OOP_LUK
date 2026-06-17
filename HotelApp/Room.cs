using System;

namespace HotelApp
{
    public class Room
    {
        public int RoomNumber { get; }
        public string RoomType { get; }
        public decimal PricePerNight { get; }
        public bool IsOccupied { get; private set; }
        public Guest CurrentGuest { get; private set; }

        public Room(int number, string type, decimal price)
        {
            RoomNumber = number;
            RoomType = type;
            PricePerNight = price;
            IsOccupied = false;
        }

        public void CheckIn(Guest guest)
        {
            if (!IsOccupied)
            {
                CurrentGuest = guest;
                IsOccupied = true;
            }
        }

        public void CheckOut()
        {
            CurrentGuest = null;
            IsOccupied = false;
        }
    }
}