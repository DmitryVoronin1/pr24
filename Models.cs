namespace pr24
{
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class Department
    {
        public string Name { get; set; }
    }

    public class User : Account
    {
        public string FullName { get; set; }
    }

    public class Client : User
    {
        public string CardNumber { get; set; }
    }

    public class Employee : User
    {
        public string Position { get; set; }
        public Department Department { get; set; }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
    }
}
