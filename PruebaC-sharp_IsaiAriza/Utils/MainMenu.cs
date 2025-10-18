using System;
using PruebaC_sharp_IsaiAriza.UI; 

namespace PruebaC_sharp_IsaiAriza.Utils
{
    public static class MainMenu
    {
        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("        🐾 MAIN MENU 🐾");
                Console.WriteLine("===================================");
                Console.WriteLine("1. Customer Management");
                Console.WriteLine("2. Inspector Management");
                Console.WriteLine("3. Vehicle Management");
                Console.WriteLine("4. Appointment Management");
                Console.WriteLine("0. Exit");
                Console.WriteLine("===================================");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CustomerMenu.Show();
                        break;
                    case "2":
                        InspectorMenu.Show();
                        break;
                    case "3":
                        VehicleMenu.Show();
                        break;
                    case "4":
                        AppointmentMenu.Show();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}