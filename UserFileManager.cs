using System;
using System.Collections.Generic;
using System.IO;

namespace pr24
{
    public static class UserFileManager
    {
        private const string FilePath = "users.txt";
        public static List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(FilePath))
            {
                var dept = new Department { Name = "Отдел продаж" };
                users.Add(new Client
                {
                    Login = "client",
                    Password = "111",
                    FullName = "Кумуков Игнатий Павлович",
                    CardNumber = "А-67"
                });
                users.Add(new Employee
                {
                    Login = "admin",
                    Password = "111",
                    FullName = "Воронин Дмитрий Игоревич",
                    Position = "директор",
                    Department = dept
                });
                SaveUsers(users);
                return users;
            }
            using (var reader = new StreamReader(FilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    var parts = line.Split(';');
                    if (parts.Length >= 5 && parts[0] == "Client")
                    {
                        users.Add(new Client
                        {
                            Login = parts[1],
                            Password = parts[2],
                            FullName = parts[3],
                            CardNumber = parts[4]
                        });
                    }
                    else if (parts.Length >= 6 && parts[0] == "Employee")
                    {
                        users.Add(new Employee
                        {
                            Login = parts[1],
                            Password = parts[2],
                            FullName = parts[3],
                            Position = parts[4],
                            Department = new Department { Name = parts[5] }
                        });
                    }
                }
            }
            return users;
        }
        public static void SaveUsers(List<User> users)
        {
            using (var writer = new StreamWriter(FilePath, false))
            {
                foreach (var user in users)
                {
                    if (user is Client client)
                    {
                        writer.WriteLine($"Client;{client.Login};{client.Password};{client.FullName};{client.CardNumber}");
                    }
                    else if (user is Employee emp)
                    {
                        string deptName = emp.Department?.Name ?? "Без отдела";
                        writer.WriteLine($"Employee;{emp.Login};{emp.Password};{emp.FullName};{emp.Position};{deptName}");
                    }
                }
            }
        }
    }
}
