using System;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;
using PruebaC_sharp_IsaiAriza.Services;

namespace PruebaC_sharp_IsaiAriza.UI
{
    public static class InspectorMenu
    {
        private static InspectorRepository _inspectorRepository = new InspectorRepository();
        private static PersonService _personService = new PersonService();
        private static InspectorService _inspectorService = new InspectorService(_inspectorRepository, _personService);

        public static void Show()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       👷‍♂️ INSPECTOR MANAGEMENT 👷‍♀️");
                Console.WriteLine("========================================");
                Console.WriteLine("1. List Inspectors");
                Console.WriteLine("2. Register Inspector");
                Console.WriteLine("3. Edit Inspector");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Select an option: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ListInspectors();
                        break;
                    case "2":
                        AddInspector();
                        break;
                    case "3":
                        EditInspector();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ListInspectors()
        {
            Console.Clear();
            Console.WriteLine("Do you want to filter by inspection type? (Y/N)");
            var filterInput = Console.ReadLine()?.Trim().ToUpper();

            InspectionType? filterType = null;
            if (filterInput == "Y")
            {
                Console.WriteLine("Inspection Types:");
                Console.WriteLine("1. Light");
                Console.WriteLine("2. Heavy");
                Console.WriteLine("3. Motorcycle");
                Console.Write("Select type: ");
                var typeInput = Console.ReadLine();

                filterType = typeInput switch
                {
                    "1" => InspectionType.Light,
                    "2" => InspectionType.Heavy,
                    "3" => InspectionType.Motorcycle,
                    _ => null
                };

                if (filterType == null)
                {
                    Console.WriteLine("Invalid type, showing all inspectors.");
                }
            }

            var inspectors = _inspectorService.GetAllInspectors();

            if (filterType != null)
            {
                inspectors = inspectors.Where(i => i.Type == filterType).ToList();
            }

            if (inspectors.Count == 0)
            {
                Console.WriteLine("No inspectors found.");
            }
            else
            {
                Console.WriteLine("Registered Inspectors:");
                foreach (var inspector in inspectors)
                {
                    Console.WriteLine(inspector.GetInfo());
                }
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void AddInspector()
        {
            Console.Clear();
            Console.WriteLine("Register a new inspector...");

            try
            {
                Console.Write("Document Type (CC, CE, NIT, Passport): ");
                var docType = Enum.Parse<DocumentType>(Console.ReadLine()!, true);

                Console.Write("Document: ");
                string document = Console.ReadLine()!;

                Console.Write("Full Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Phone: ");
                string phone = Console.ReadLine()!;

                Console.Write("Email: ");
                string email = Console.ReadLine()!;

                Console.Write("Address: ");
                string address = Console.ReadLine()!;

                Console.WriteLine("Inspection Type:");
                Console.WriteLine("1. Light");
                Console.WriteLine("2. Heavy");
                Console.WriteLine("3. Motorcycle");
                Console.Write("Select type: ");
                var typeInput = Console.ReadLine();

                InspectionType type = typeInput switch
                {
                    "1" => InspectionType.Light,
                    "2" => InspectionType.Heavy,
                    "3" => InspectionType.Motorcycle,
                    _ => throw new Exception("Invalid inspection type")
                };

                _inspectorService.CreateInspector(docType, document, name, phone, email, address, type);
                Console.WriteLine("Inspector registered successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void EditInspector()
        {
            Console.Clear();
            Console.WriteLine("Edit inspector information...");

            try
            {
                Console.Write("Enter inspector ID: ");
                Guid inspectorId = Guid.Parse(Console.ReadLine()!);

                var inspector = _inspectorService.GetInspectorById(inspectorId);
                if (inspector == null)
                {
                    Console.WriteLine("Inspector not found.");
                }
                else
                {
                    Console.WriteLine("1. Change Name");
                    Console.WriteLine("2. Change Document");
                    Console.WriteLine("3. Change Phone");
                    Console.WriteLine("4. Change Email");
                    Console.WriteLine("5. Change Address");
                    Console.WriteLine("6. Change Inspection Type");
                    Console.Write("Select attribute to edit: ");
                    string option = Console.ReadLine()!;

                    switch (option)
                    {
                        case "1":
                            Console.Write("New Name: ");
                            string newName = Console.ReadLine()!;
                            _inspectorService.UpdateInspectorName(inspectorId, newName);
                            break;
                        case "2":
                            Console.Write("New Document Type (CC, CE, NIT, Passport): ");
                            var newDocType = Enum.Parse<DocumentType>(Console.ReadLine()!, true);
                            Console.Write("New Document: ");
                            string newDoc = Console.ReadLine()!;
                            _inspectorService.UpdateInspectorDocument(inspectorId, newDocType, newDoc);
                            break;
                        case "3":
                            Console.Write("New Phone: ");
                            string newPhone = Console.ReadLine()!;
                            _inspectorService.UpdateInspectorPhone(inspectorId, newPhone);
                            break;
                        case "4":
                            Console.Write("New Email: ");
                            string newEmail = Console.ReadLine()!;
                            _inspectorService.UpdateInspectorEmail(inspectorId, newEmail);
                            break;
                        case "5":
                            Console.Write("New Address: ");
                            string newAddress = Console.ReadLine()!;
                            _inspectorService.UpdateInspectorAddress(inspectorId, newAddress);
                            break;
                        case "6":
                            Console.WriteLine("New Inspection Type:");
                            Console.WriteLine("1. Light");
                            Console.WriteLine("2. Heavy");
                            Console.WriteLine("3. Motorcycle");
                            Console.Write("Select type: ");
                            var newTypeInput = Console.ReadLine();

                            InspectionType newType = newTypeInput switch
                            {
                                "1" => InspectionType.Light,
                                "2" => InspectionType.Heavy,
                                "3" => InspectionType.Motorcycle,
                                _ => throw new Exception("Invalid inspection type")
                            };

                            _inspectorService.UpdateInspectorType(inspectorId, newType);
                            break;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }

                    Console.WriteLine("Inspector updated successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }
    }
}
