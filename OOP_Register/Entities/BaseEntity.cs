namespace OOP_Register.Entities
{
    internal abstract class BaseEntity
    {
        protected BaseEntity(int id, bool isActive, DateTime createdAt)
        {
            Id = id;
            IsActive = isActive;
            CreatedAt = createdAt;
        }

        public int Id { get; private set;  }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; private set; }

        public void ShowInfo(string username, string email, int age)
        {
            Console.WriteLine($"Username: {username}, Email: {email}, Age: {age}, Created time: {CreatedAt}");
        }

        public abstract string CalculateDiscount();
        public virtual void UpdatePassword()
        {
            Console.WriteLine("Password update...");
        }
    }
}
