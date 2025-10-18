using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Interfaces;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Repositories
{
    public class VehicleService : IVehicleRepository
    {
        // Add a vehicle to a specific customer
        public void Add(Guid customerId, Vehicle vehicle)
        {
            var customer = Database.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null) throw new KeyNotFoundException("Customer not found.");

            // Assign the vehicle's CustomerId automatically
            vehicle = new Vehicle(vehicle.Plate, vehicle.Brand, vehicle.Model, vehicle.Year, vehicle.Type, customerId);
            customer.Vehicles.Add(vehicle);
        }

        // Get a vehicle by plate globally
        public Vehicle? GetByPlate(string plate)
        {
            return Database.Customers
                .SelectMany(c => c.Vehicles)
                .FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
        }

        // Get all vehicles of a customer
        public IReadOnlyList<Vehicle> GetByCustomerId(Guid customerId)
        {
            var customer = Database.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null) throw new KeyNotFoundException("Customer not found.");

            return customer.Vehicles.AsReadOnly();
        }

        // Generic method to get a vehicle by plate and customer
        private Vehicle GetVehicle(Guid customerId, string plate)
        {
            var vehicle = GetByCustomerId(customerId)
                .FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");
            return vehicle;
        }

        // Update vehicle attributes
        public void ChangePlate(Guid customerId, string oldPlate, string newPlate)
        {
            var vehicle = GetVehicle(customerId, oldPlate);
            vehicle.ChangePlate(newPlate);
        }

        public void ChangeBrand(Guid customerId, string plate, string newBrand)
        {
            var vehicle = GetVehicle(customerId, plate);
            vehicle.ChangeBrand(newBrand);
        }

        public void ChangeModel(Guid customerId, string plate, string newModel)
        {
            var vehicle = GetVehicle(customerId, plate);
            vehicle.ChangeModel(newModel);
        }

        public void ChangeYear(Guid customerId, string plate, int newYear)
        {
            var vehicle = GetVehicle(customerId, plate);
            vehicle.ChangeYear(newYear);
        }

        public void ChangeVehicleType(Guid customerId, string plate, VehicleType type)
        {
            var vehicle = GetVehicle(customerId, plate);
            vehicle.ChangeType(type);
        }

        // Remove a vehicle from a customer
        public void Remove(Guid customerId, string plate)
        {
            var customer = Database.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null) throw new KeyNotFoundException("Customer not found.");

            var vehicle = GetVehicle(customerId, plate);
            customer.Vehicles.Remove(vehicle);
        }

        // List all vehicles in the system
        public IReadOnlyList<Vehicle> GetAll()
        {
            return Database.Customers.SelectMany(c => c.Vehicles).ToList().AsReadOnly();
        }
    }
}

