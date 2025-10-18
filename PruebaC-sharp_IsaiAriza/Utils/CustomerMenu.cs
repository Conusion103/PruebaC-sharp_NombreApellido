using System;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;
using PruebaC_sharp_IsaiAriza.Services;

namespace PruebaC_sharp_IsaiAriza.UI
{
    public static class CustomerMenu
    {
        // Crear las instancias necesarias para CustomerService
        private static readonly PersonService _personService = new PersonService();
        private static readonly CustomerRepository _customerRepository = new CustomerRepository();
        private static readonly CustomerService _customerService = new CustomerService(_customerRepository, _personService);

        public static void Show()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("       🐾 CUSTOMER MANAGEMENT 🐾");
                Console.WriteLine("===================================");
                Console.WriteLine("1. List Customers");
                Console.WriteLine("2. Add Customer");
                Console.WriteLine("3. Edit Customer");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("===================================");
                Console.Write("Select an option: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ListCustomers();
                        break;
                    case "2":
                        AddCustomer();
                        break;
                    case "3":
                        EditCustomer();
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ListCustomers()
        {
            Console.Clear();
            var customers = _customerService.GetAllCustomers();
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
            }
            else
            {
                foreach (var customer in customers)
                {
                    Console.WriteLine(customer.GetInfo());
                }
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void AddCustomer()
        {
            Console.Clear();
            Console.WriteLine("Adding a new customer...");

            try
            {
                Console.Write("Document Type (CC, CE, NIT, Passport): ");
                var docType = Enum.Parse<DocumentType>(Console.ReadLine()!, true);

                Console.Write("Document: ");
                string document = Console.ReadLine()!;

                Console.Write("Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Phone: ");
                string phone = Console.ReadLine()!;

                Console.Write("Email: ");
                string email = Console.ReadLine()!;

                Console.Write("Address: ");
                string address = Console.ReadLine()!;

                _customerService.CreateCustomer(docType, document, name, phone, email, address);
                Console.WriteLine("Customer added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void EditCustomer()
        {
            Console.Clear();
            Console.WriteLine("Editing a customer...");

            try
            {
                Console.Write("Enter Customer ID: ");
                Guid customerId = Guid.Parse(Console.ReadLine()!);

                var customer = _customerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                }
                else
                {
                    Console.WriteLine("1. Change Name");
                    Console.WriteLine("2. Change Document");
                    Console.WriteLine("3. Change Phone");
                    Console.WriteLine("4. Change Email");
                    Console.WriteLine("5. Change Address");
                    Console.Write("Select attribute to edit: ");
                    string option = Console.ReadLine()!;

                    switch (option)
                    {
                        case "1":
                            Console.Write("New Name: ");
                            string newName = Console.ReadLine()!;
                            _customerService.UpdateCustomerName(customerId, newName);
                            break;
                        case "2":
                            Console.Write("New Document Type (CC, CE, NIT, Passport): ");
                            var newDocType = Enum.Parse<DocumentType>(Console.ReadLine()!, true);
                            Console.Write("New Document: ");
                            string newDoc = Console.ReadLine()!;
                            _customerService.UpdateCustomerDocument(customerId, newDocType, newDoc);
                            break;
                        case "3":
                            Console.Write("New Phone: ");
                            string newPhone = Console.ReadLine()!;
                            _customerService.UpdateCustomerPhone(customerId, newPhone);
                            break;
                        case "4":
                            Console.Write("New Email: ");
                            string newEmail = Console.ReadLine()!;
                            _customerService.UpdateCustomerEmail(customerId, newEmail);
                            break;
                        case "5":
                            Console.Write("New Address: ");
                            string newAddress = Console.ReadLine()!;
                            _customerService.UpdateCustomerAddress(customerId, newAddress);
                            break;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }

                    Console.WriteLine("Customer updated successfully!");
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
