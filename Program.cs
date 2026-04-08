using Microsoft.Data.Sqlite;
using System;

namespace HabitLogger
{
    internal class Program
    {
        static string connectionString = @"Data Source=habit-Tracker.db";
        static void Main(string[] args)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var tableCmd = connection.CreateCommand();

                tableCmd.CommandText =
                    @"CREATE TABLE IF NOT EXISTS drinking_water(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Data TEXT,
                        Quantity INTEGER
                        )";

                tableCmd.ExecuteNonQuery();

                connection.Close();
            }

            Menu();
        }


        static void Menu()
        {
            Console.Clear();
            bool choice = false;

            while (choice == false)
            {
                Console.Clear();
                bool closeApp = false;
                while (closeApp == false)
                {

                    Console.WriteLine("\n\nMAIN MENU");
                    Console.WriteLine("\nWhat would you like to do?");
                    Console.WriteLine("\nType 0 to Close Application.");
                    Console.WriteLine("Type 1 to View All Records.");
                    Console.WriteLine("Type 2 to Insert Record.");
                    Console.WriteLine("Type 3 to Delete Record.");
                    Console.WriteLine("Type 4 to Update Record");
                    Console.WriteLine("----------------------------------------------\n");

                    var command = GetUserInput();

                    switch (command)
                    {
                        case 0:
                            Environment.Exit(0);
                            break;
                        //case 1:
                        //    ShowAllRecords();
                        //    break;
                        //case 2:
                        //    Insert();
                        //    break;
                        //case 3:
                        //    Delete();
                        //    break;
                        //case 4:
                        //    Update();
                        //    break;
                        default:
                            Console.WriteLine("It's funny");
                            Environment.Exit(0);
                            break;
                    }
                }
            }
        }


        private static void ShowAllRecords()
        {
            Console.Clear();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();

            }
        }


        internal static int GetUserInput()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                bool userInput = int.TryParse(input, out int number);

                if (userInput == true && (number <= 5 && number >= 0))
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("Input a number from 0 to 5 ");
                }
            }
        }
    }
}
