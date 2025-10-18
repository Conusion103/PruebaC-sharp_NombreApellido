using System;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;
using PruebaC_sharp_IsaiAriza.Services;

// Alias para evitar conflicto entre VehicleService del repo y el servicio real
using VehicleServiceSvc = PruebaC_sharp_IsaiAriza.Services.VehicleService;
using VehicleServiceRepo = PruebaC_sharp_IsaiAriza.Repositories.VehicleService;

namespace PruebaC_sharp_IsaiAriza.Utils
{
    public static class VehicleMenu
    {
        // Repositorios
        private static readonly VehicleRepository _vehicleRepository = new VehicleRepository();
        private static readonly CustomerRepository _customerRepository = new CustomerRepository();
        private static readonly PersonService _personService = new PersonService();

        // Servicios
        private static readonly VehicleServiceSvc _vehicleService = new VehicleServiceSvc(_vehicleRepository);
        private static readonly CustomerService _customerService = new CustomerService(_customerRepository, _personService);

        public static void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Vehicle Management ===");
                Console.WriteLine("1. Register vehicle to a customer");
                Console.WriteLine("2. Edit vehicle information");
                Console.WriteLine("3. List all vehicles of a customer");
                Console.WriteLine("4. Search vehicle by plate");
                Console.WriteLine("0. Back to main menu");
                Console.Write("Choose an option: ");
                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        RegisterVehicle();
                        break;
                    case "2":
                        EditVehicle();
                        break;
                    case "3":
                        ListVehiclesByCustomer();
                        break;
                    case "4":
                        SearchVehicleByPlate();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void RegisterVehicle()
        {
            Console.Clear();
            Console.WriteLine("--- Register Vehicle ---");

            var customerId = GetCustomerIdFromUser();
            if (customerId == Guid.Empty) return;

            Console.Write("Enter vehicle plate: ");
            var plate = Console.ReadLine()?.Trim();

            Console.Write("Enter vehicle brand: ");
            var brand = Console.ReadLine()?.Trim();

            Console.Write("Enter vehicle model: ");
            var model = Console.ReadLine()?.Trim();

            Console.Write("Enter vehicle year: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Invalid year.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Select vehicle type:");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Motorcycle");
            Console.WriteLine("3. Truck");
            Console.Write("Option: ");
            var typeOption = Console.ReadLine();

            VehicleType type;
            switch (typeOption)
            {
                case "1":
                    type = VehicleType.Car;
                    break;
                case "2":
                    type = VehicleType.Motorcycle;
                    break;
                case "3":
                    type = VehicleType.Truck;
                    break;
                default:
                    Console.WriteLine("Invalid vehicle type.");
                    Console.ReadKey();
                    return;
            }

            try
            {
                _vehicleService.CreateVehicle(customerId, plate!, brand!, model!, year, type);
                Console.WriteLine("Vehicle registered successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void EditVehicle()
        {
            Console.Clear();
            Console.WriteLine("--- Edit Vehicle ---");

            var customerId = GetCustomerIdFromUser();
            if (customerId == Guid.Empty) return;

            Console.Write("Enter current vehicle plate: ");
            var oldPlate = Console.ReadLine()?.Trim();
            var vehicle = _vehicleService.GetCustomerVehicles(customerId)
                .FirstOrDefault(v => v.Plate.Equals(oldPlate, StringComparison.OrdinalIgnoreCase));

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Select attribute to edit:");
            Console.WriteLine("1. Plate");
            Console.WriteLine("2. Brand");
            Console.WriteLine("3. Model");
            Console.WriteLine("4. Year");
            Console.WriteLine("5. Vehicle Type");
            Console.Write("Option: ");
            var option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        Console.Write("Enter new plate: ");
                        var newPlate = Console.ReadLine()?.Trim();
                        _vehicleService.UpdateVehiclePlate(customerId, oldPlate!, newPlate!);
                        Console.WriteLine("Plate updated successfully.");
                        break;
                    case "2":
                        Console.Write("Enter new brand: ");
                        var newBrand = Console.ReadLine()?.Trim();
                        _vehicleService.UpdateVehicleBrand(customerId, oldPlate!, newBrand!);
                        Console.WriteLine("Brand updated successfully.");
                        break;
                    case "3":
                        Console.Write("Enter new model: ");
                        var newModel = Console.ReadLine()?.Trim();
                        _vehicleService.UpdateVehicleModel(customerId, oldPlate!, newModel!);
                        Console.WriteLine("Model updated successfully.");
                        break;
                    case "4":
                        Console.Write("Enter new year: ");
                        if (!int.TryParse(Console.ReadLine(), out int newYear))
                        {
                            Console.WriteLine("Invalid year.");
                            break;
                        }
                        _vehicleService.UpdateVehicleYear(customerId, oldPlate!, newYear);
                        Console.WriteLine("Year updated successfully.");
                        break;
                    case "5":
                        Console.WriteLine("Select new vehicle type:");
                        Console.WriteLine("1. Car");
                        Console.WriteLine("2. Motorcycle");
                        Console.WriteLine("3. Truck");
                        Console.Write("Option: ");
                        var typeOption = Console.ReadLine();

                        VehicleType newType;
                        switch (typeOption)
                        {
                            case "1":
                                newType = VehicleType.Car;
                                break;
                            case "2":
                                newType = VehicleType.Motorcycle;
                                break;
                            case "3":
                                newType = VehicleType.Truck;
                                break;
                            default:
                                Console.WriteLine("Invalid vehicle type.");
                                Console.ReadKey();
                                return;
                        }
                        _vehicleService.UpdateVehicleType(customerId, oldPlate!, newType);
                        Console.WriteLine("Vehicle type updated successfully.");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void ListVehiclesByCustomer()
        {
            Console.Clear();
            Console.WriteLine("--- List Vehicles by Customer ---");

            var customerId = GetCustomerIdFromUser();
            if (customerId == Guid.Empty) return;

            var vehicles = _vehicleService.GetCustomerVehicles(customerId);
            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles found for this customer.");
            }
            else
            {
                foreach (var vehicle in vehicles)
                {
                    Console.WriteLine(vehicle);
                }
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void SearchVehicleByPlate()
        {
            Console.Clear();
            Console.WriteLine("--- Search Vehicle by Plate ---");
            Console.Write("Enter vehicle plate: ");
            var plate = Console.ReadLine()?.Trim();

            var vehicle = _vehicleService.GetAllVehicles()
                .FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
            }
            else
            {
                Console.WriteLine(vehicle);
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static Guid GetCustomerIdFromUser()
        {
            Console.Write("Enter customer ID (GUID): ");
            var input = Console.ReadLine()?.Trim();

            if (!Guid.TryParse(input, out Guid customerId))
            {
                Console.WriteLine("Invalid ID format.");
                Console.ReadKey();
                return Guid.Empty;
            }

            var customer = _customerService.GetCustomerById(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                Console.ReadKey();
                return Guid.Empty;
            }
            return customer.Id;
        }
    }
}
