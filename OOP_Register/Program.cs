using OOP_Register.Entities;
using OOP_Register.Data;

var users = MockData.Users;
UserClass user = new UserClass(1, true, DateTime.Now, "sherq", "sherq@gmail.co", "A123456!", 21);
user.ShowInfo(user.UserName, user.Email, user.Age);

string username;
do 
{
    Console.Write("Username: ");
    username = Console.ReadLine();
    if (users.Any(user => user.UserName == username))
    {
        Console.WriteLine("Bu username artiq movcuddur. Yeniden cehd et.");
    }
} while (users.Any(user => user.UserName == username));

Console.Write("email: "); 
string email = Console.ReadLine();
Console.Write("password: "); 
string password = Console.ReadLine();
Console.Write("age: ");
int age = int.Parse(Console.ReadLine());


