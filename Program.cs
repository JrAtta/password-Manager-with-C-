using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;

namespace exercises
{
    internal class Program
    {
        /* 
         [ Password Manager]
        1- list all the passwords
        2- add or update apassword
        3- get a password
        4- delete a password 
        */
        private static Dictionary<string, string> passwords = new Dictionary<string, string>();
        static void Main(string[] args)
        {

            readPasswordsFromFile();
            while (true)
            {
                Console.WriteLine("Password Manager");
                Console.WriteLine("1. List all passwords");
                Console.WriteLine("2. Add or update a password");
                Console.WriteLine("3. Get a password");
                Console.WriteLine("4. Delete a password");
                Console.WriteLine("5. Search for a password");
                Console.WriteLine("6. Count passwords");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                int choice = int.TryParse(Console.ReadLine(), out int value) ? value : 0;


                switch (choice)
                {

                    case 1:
                        listAllPassowrds();
                        break;
                    case 2:
                        addOrUpdatePassowrd();
                        break;
                    case 3:
                        getPassowrd();
                        break;
                    case 4:
                        deletePassowrd();
                        break;
                    case 5:
                        searchPassowrd();
                        break;
                    case 6:
                        countPasswords();
                        break;
                    case 7:
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;

                }
                Console.WriteLine("___________________________________________");
            }


        }

        private static void countPasswords()
        {
            string count = passwords.Count.ToString();
            Console.WriteLine($"Total passwords: {count}");
        }

        private static void searchPassowrd()
        {
            Console.Write("Enter the name of the password to search: ");
            string searchTerm = Console.ReadLine() ?? "";

            bool found = false;

            foreach (var pair in passwords)
            {
                if (pair.Key.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Found: {pair.Key}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching passwords found.");
            }



        }

        private static void readPasswordsFromFile()
        {

            string filePath = "passwords.txt";
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {

                    int equalIndex = line.IndexOf("=");
                    if (equalIndex != -1)
                    {
                        string name = line.Substring(0, equalIndex).Trim();
                        string password = line.Substring(equalIndex + 1).Trim();
                        passwords[name] = password;
                    }
                }
            }
        }
        private static void savePasswordsToFile()
        {
            var sb = new StringBuilder();
            foreach (var pair in passwords)
            {
                sb.AppendLine($"{pair.Key} = {pair.Value}");
            }
            File.WriteAllText("passwords.txt", sb.ToString());
        }

        private static void deletePassowrd()
        {
            Console.Write("Enter the name of the password to delete: ");
            string name = Console.ReadLine() ?? "";


            if (passwords.ContainsKey(name))
            {
                Console.WriteLine($"Are you sure you want to delete the password for '{name}'? (y/n)");
                string confirm = Console.ReadLine() ?? "";
                if (confirm.ToLower() == "y")
                {
                    passwords.Remove(name);
                    savePasswordsToFile();
                    Console.WriteLine("Password deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Deletion canceled.");
                }
            }
            else
            {
                Console.WriteLine("Password not found.");
            }
            Console.WriteLine("___________________________________________");

        }


        private static void getPassowrd()
        {
            Console.Write("Enter the name of the password to get: ");
            string name = Console.ReadLine() ?? "";
            if (passwords.ContainsKey(name))
            {
                Console.WriteLine($"Password of name[{name}] = {passwords[name]}");
            }
            else
            {
                Console.WriteLine("Password not found.");
            }
            Console.WriteLine("___________________________________________");

        }

        private static void addOrUpdatePassowrd()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("hint/ in this step if the name is exist, it will be updated; otherwise, it will be added.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" Enter the name of the password: ");
            string name = Console.ReadLine() ?? "";
            Console.Write(" Enter the password: ");
            string password = Console.ReadLine() ?? "";
            passwords[name] = password;
            savePasswordsToFile();
            Console.WriteLine("___________________________________________");

        }


        private static void listAllPassowrds()
        {
            if (passwords.Count == 0)
            {
                Console.WriteLine("No passwords found.");
            }
            string hiddenPassword = new string('*', 8);

            foreach (KeyValuePair<string, string> pair in passwords)
            {
                Console.WriteLine($" {pair.Key} = {hiddenPassword}");
            }

            Console.WriteLine("___________________________________________");

        }
    }
}
