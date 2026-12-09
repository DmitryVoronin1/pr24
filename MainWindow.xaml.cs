using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace pr24
{
    public partial class MainWindow : Window
    {
        List<User> users = new List<User>();
        List<Book> books = new List<Book>();

        public MainWindow()
        {
            InitializeComponent();
            LoadTestData();
        }

        private void LoadTestData()
        {
            Department dep = new Department { Name = "крутая библиотека им шакурова э.р." };

            users.Add(new Client
            {
                Login = "client",
                Password = "987654321",
                FullName = "Кумуков Ихнатий",
                CardNumber = "A-67"
            });

            users.Add(new Employee
            {
                Login = "admin",
                Password = "123456789",
                FullName = "Воронин Дмитро",
                Position = "Дириктор",
                Department = dep
            });

            books.Add(new Book { Title = "Прямая речь", Author = "В.В. Путин ", Year = 2008 });
            books.Add(new Book { Title = "Война и мир", Author = "Л.Н. Толстой", Year = 1869 });
            books.Add(new Book { Title = "Преступление и наказание", Author = "Ф.М. Достоевский", Year = 1866 });
            books.Add(new Book { Title = "Мастер и Маргарита", Author = "М.А. Булгаков", Year = 1967 });
            books.Add(new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949 });
            books.Add(new Book { Title = "Гарри Поттер", Author = "Дж. К. Роулинг", Year = 1997 });
            books.Add(new Book { Title = "Дело в шпильке.Советы стильной блондинки", Author = "О.И. Бузова", Year = 2007 });
            books.Add(new Book { Title = "Цена счастья", Author = "О.И. Бузова", Year = 2016 });

        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            User foundUser = null;
            foreach (User u in users)
            {
                if (u.Login == login && u.Password == password)
                {
                    foundUser = u;
                    break;
                }
            }

            if (foundUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
                return;
            }

            LoginPanel.Visibility = Visibility.Collapsed;

            if (foundUser is Client client)
            {
                ClientPanel.Visibility = Visibility.Visible;
                ClientInfoText.Text = $"Клиент: {client.FullName} (Билет №{client.CardNumber})";
                BooksListBox.ItemsSource = books;
            }
            else if (foundUser is Employee emp)
            {
                EmployeePanel.Visibility = Visibility.Visible;
                EmployeeInfoText.Text = $"Сотрудник: {emp.FullName} | {emp.Position} ({emp.Department.Name})";
                BooksDataGrid.ItemsSource = books;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginBox.Text = "";
            PasswordBox.Password = "";

            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}
