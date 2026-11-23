namespace OOP_Register.Entities
{
    internal class UserClass : BaseEntity
    {
        // encapsuleler
        private string _password;
        private int _age;
        private string _email;
        private string _username;

        // properties
        public bool IsValid { get; private set; } = true;
        public string UserName 
        { 
            get {  return _username; }
            set 
            {
                value = value.Trim().ToLower();
                _username = value;
            }
        }
        public string Email
        {
            get { return _email; }
            set
            {
                value = value.Trim();
                if (!value.Contains("@") || !value.EndsWith(".com"))
                {
                    Console.WriteLine("Email is not valid.");
                    IsValid = false;
                }
                else
                {
                    _email = value;
                }
            }
        }
        public string Password
        {
            get { return _password; }
            set
            {
                value = value.Trim();
                if (value.Length < 6)
                {
                    Console.WriteLine("Password 6 simvoldan az olmamalidir.");
                    IsValid = false;
                }
                else
                {
                    if (!value.Any(x => x >= 'A' && x <= 'Z') || !value.Any(x => "!@#$%^&*".Contains(x)))
                    {
                        Console.WriteLine("Password daxilinde en azi 1 boyuk herf, 1 simvol olmalidir.");
                        IsValid = false;
                    }
                    else
                    {
                        _password = value;
                    }
                }
            }
        }
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Yas menfi ola bilmez.");
                    IsValid = false;
                }
                else
                {
                    _age = value;
                }
            }
        }

        public UserClass(int id, bool isActive, DateTime createdAt, string username, string email, string password, int age) : base(id, isActive, createdAt)
        {
            UserName = username;
            Email = email;
            Password = password;
            Age = age;
        }

        public override string CalculateDiscount()
        {
            int discount;
            if (Age < 18) discount = 20;
            else if (Age <= 50) discount = 40;
            else discount = 50;
            return $"Yaşınız {Age} olduğu üçün siz {discount}% endirim qazanırsız.";
        }

        public override void UpdatePassword()
        {
            Console.Write("Köhnə şifrənizi daxil edin: ");
            string oldPassword = Console.ReadLine();

            if (oldPassword != Password)
            {
                Console.WriteLine("Köhnə şifrə yanlışdır");
                return;
            }
            string newPassword;
            do
            {
                Console.Write("Yeni şifrənizi daxil edin: ");
                newPassword = Console.ReadLine();

                if (newPassword.Length < 6 ||
                    !newPassword.Any(x => x >= 'A' && x <= 'Z') ||
                    !newPassword.Any(x => "!@#$%^&*".Contains(x)))
                {
                    Console.WriteLine("Password 6 simvoldan az olmamalidir, password daxilinde en azi 1 boyuk herf, 1 simvol olmalidir.");
                }

            } while (newPassword.Length < 6 ||
                     !newPassword.Any(x => x >= 'A' && x <= 'Z') ||
                     !newPassword.Any(x => "!@#$%^&*".Contains(x)));

            Password = newPassword;

            Console.WriteLine("Şifrəniz yeniləndi");
        }
    }
}
