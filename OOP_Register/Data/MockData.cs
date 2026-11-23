using OOP_Register.Entities;

namespace OOP_Register.Data
{
    internal static class MockData
    {
        public static UserClass[] Users = new UserClass[]
        {
        new UserClass(1, true, new DateTime(2026, 11, 22), "salam", "salam@gmail.com", "Salam123!!", 21),
        new UserClass(2, true, new DateTime(2026, 11, 22), "ali", "ali@gmail.com", "Ali12345!", 20),
        };
    }
}