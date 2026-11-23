using OOP_Register.Entities;
using OOP_Register.Data;

Console.OutputEncoding = System.Text.Encoding.UTF8;

UserClass[] users = MockData.Users;
bool loop;

UserClass newUser;
do
{
    // username
    string username;
    do
    {
        Console.Write("Username: ");
        username = Console.ReadLine().Trim().ToLower();
        loop = false;
        foreach (UserClass user in users)
        {
            if (user.UserName == username)
            {
                loop = true;
                break;
            }
        }
        if (loop) Console.WriteLine("Bu username mövcuddur. Yenidən cəhd edin.");
    } while (loop);

    // email
    string email;
    do
    {
        Console.Write("Email: ");
        email = Console.ReadLine().Trim().ToLower();
        loop = false;
        foreach (UserClass user in users)
        {
            if (user.Email == email)
            {
                loop = true;
                break;
            }
        }
        if (loop) Console.WriteLine("Bu email mövcuddur. Yenidən cəhd edin.");
    } while (loop);

    // password
    Console.Write("Password: ");
    string password = Console.ReadLine().Trim();

    // age
    string ageStr;
    int age = 0;
    do
    {
        Console.Write("Age: ");
        ageStr = Console.ReadLine().Trim();
        loop = false;
        if (int.TryParse(ageStr, out int intA))
        {
            age = intA;
            loop = true;
            break;
        }
        else
        {
            Console.WriteLine("Düzgün yaş daxil edin.");
        }
    } while (loop);

    // id
    int id = users.Length + 1;

    newUser = new UserClass(
        id, true, DateTime.Now,
        username, email, password, age);

} while (!newUser.IsValid);

newUser.ShowInfo(newUser.UserName, newUser.Email, newUser.Age);
Console.WriteLine(newUser.CalculateDiscount());
newUser.UpdatePassword();