namespace HotelApp
{
    public class Guest
    {
        public string FullName { get; }
        public string Passport { get; }

        public Guest(string fullName, string passport)
        {
            FullName = fullName;
            Passport = passport ?? "";
        }
    }
}