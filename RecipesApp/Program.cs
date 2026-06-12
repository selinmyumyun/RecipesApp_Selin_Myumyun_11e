using RecipesApp.Controllers;
using RecipesApp.Data.Context;
using RecipesApp.Data.Models;

namespace RecipesApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using (var context = new MyContext())
            {
                UserController userController = new UserController(context);
                bool running = true;

                while (running)
                {
                    Console.Clear();
                    Console.WriteLine("==================================================");
                    Console.WriteLine("    ПРОГРАМА ЗА УПРАВЛЕНИЕ НА ПОТРЕБИТЕЛИ");
                    Console.WriteLine("==================================================");
                    Console.WriteLine("[1] Добавяне на нов потребител");
                    Console.WriteLine("[2] Обновяване на съществуващ потребител");
                    Console.WriteLine("[3] Изтриване на потребител");
                    Console.WriteLine("[4] Преглед на всички потребители");
                    Console.WriteLine("[5] Изход");
                    Console.WriteLine("==================================================");
                    Console.Write("Изберете опция (1-5): ");

                    string choice = Console.ReadLine();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AddNewUser(userController);
                            break;
                        case "2":
                            UpdateExistingUser(userController);
                            break;
                        case "3":
                            DeleteUser(userController);
                            break;
                        case "4":
                            ShowAllUsers(userController);
                            break;
                        case "5":
                            running = false;
                            Console.WriteLine("Довиждане!");
                            break;
                        default:
                            Console.WriteLine("Невалидна опция! Натиснете клавиш...");
                            Console.ReadKey();
                            break;
                    }
                }
            }
        }

       
        static void AddNewUser(UserController userController)
        {
            Console.WriteLine("--- СЪЗДАВАНЕ НА НОВ ПОТРЕБИТЕЛ ---");

            Console.Write("Въведете първо име: ");
            string firstName = Console.ReadLine();
            Console.Write("Въведете фамилия: ");
            string lastName = Console.ReadLine();

            int age;
            Console.Write("Въведете възраст (18-81): ");
            while (!int.TryParse(Console.ReadLine(), out age) || age < 18 || age > 81)
            {
                Console.Write("Невалидна възраст! Въведете отново: ");
            }

            Console.Write("Въведете потребителско име: ");
            string username = Console.ReadLine();
            Console.Write("Въведете парола: ");
            string password = Console.ReadLine();
            Console.Write("Въведете имейл: ");
            string email = Console.ReadLine();

            User newUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Age = age,
                Username = username,
                Password = password,
                Email = email
            };

            userController.Add(newUser);
            Console.WriteLine("\n-> Потребителят е добавен успешно! Натиснете клавиш...");
            Console.ReadKey();
        }

        
        static void UpdateExistingUser(UserController userController)
        {
            Console.WriteLine("--- ОБНОВЯВАНЕ НА ПОТРЕБИТЕЛ ---");
            ShowAllUsersShort(userController); 

            Console.Write("\nВъведете ID на потребителя, който искате да промените: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var userToUpdate = userController.GetById(id);
                if (userToUpdate != null)
                {
                    Console.WriteLine($"\nПроменяте потребител: {userToUpdate.FirstName} {userToUpdate.LastName}");

                    Console.Write("Ново първо име (оставете празно за без промяна): ");
                    string firstName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(firstName)) userToUpdate.FirstName = firstName;

                    Console.Write("Нова фамилия (оставете празно за без промяна): ");
                    string lastName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(lastName)) userToUpdate.LastName = lastName;

                    Console.Write("Нова възраст (или 0 за без промяна): ");
                    if (int.TryParse(Console.ReadLine(), out int age) && age >= 18 && age <= 81)
                    {
                        userToUpdate.Age = age;
                    }

                    Console.Write("Нова парола (оставете празно за без промяна): ");
                    string password = Console.ReadLine();
                    if (!string.IsNullOrEmpty(password)) userToUpdate.Password = password;

                    userController.Update(userToUpdate);
                    Console.WriteLine("\n-> Данните бяха обновени успешно!");
                }
                else
                {
                    Console.WriteLine("Потребител с такова ID не съществува!");
                }
            }
            Console.WriteLine("Натиснете клавиш...");
            Console.ReadKey();
        }

        
        static void DeleteUser(UserController userController)
        {
            Console.WriteLine("--- ИЗТРИВАНЕ НА ПОТРЕБИТЕЛ ---");
            ShowAllUsersShort(userController);

            Console.Write("\nВъведете ID на потребителя за изтриване: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var user = userController.GetById(id);
                if (user != null)
                {
                    userController.Delete(id);
                    Console.WriteLine($"\n-> Потребителят {user.FirstName} {user.LastName} беше изтрит успешно от базата данни!");
                }
                else
                {
                    Console.WriteLine("Потребител с такова ID не беше намерен!");
                }
            }
            Console.WriteLine("Натиснете клавиш...");
            Console.ReadKey();
        }

        
        static void ShowAllUsers(UserController userController)
        {
            Console.WriteLine("--- СПИСЪК С ВСИЧКИ ПОТРЕБИТЕЛИ ---");
            var allUsers = userController.GetAll();
            if (allUsers.Count == 0)
            {
                Console.WriteLine("Базата данни е празна.");
            }
            foreach (var user in allUsers)
            {
                Console.WriteLine($"ID: {user.Id} | Име: {user.FirstName} {user.LastName} | Възраст: {user.Age} г. | Потребител: {user.Username} | Имейл: {user.Email}");
            }
            Console.WriteLine("\nНатиснете клавиш за връщане към менюто...");
            Console.ReadKey();
        }

        
        static void ShowAllUsersShort(UserController userController)
        {
            var allUsers = userController.GetAll();
            foreach (var user in allUsers)
            {
                Console.WriteLine($"[ID: {user.Id}] - {user.FirstName} {user.LastName} ({user.Username})");
            }
        }
    }
}

