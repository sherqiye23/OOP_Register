using System;
using System.Collections.Generic;
using OOP_Register.Entities;

namespace OOP_Register.Data
{
    internal static class MockData
    {
        public static List<UserClass> Users = new List<UserClass>
        {
            {
                new UserClass(
                1,
                true,
                new DateTime(2026, 11, 22, 23, 6, 35),
                "salam",
                "salam@gmail.com",
                "Salam123!!",
                21
            )
            }
        };
    }
}