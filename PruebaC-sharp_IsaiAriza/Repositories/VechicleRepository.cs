using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Interfaces;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        // Add a vehicle to a specific customer
        public void Add(Guid customerId, Vehicle vehicle)
        {
            var customer = Database.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null) throw new KeyNotFoundException("Customer not found.");

            customer.Vehicles.Add(vehicle);
        }

        // Get a vehicle by plate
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

        // Update vehicle attributes
        public void ChangePlate(Guid customerId, string oldPlate, string newPlate)
        {
            var vehicle = GetByCustomerId(customerId).FirstOrDefault(v => v.Plate.Equals(oldPlate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            vehicle.ChangePlate(newPlate);
        }

        public void ChangeBrand(Guid customerId, string plate, string newBrand)
        {
            var vehicle = GetByCustomerId(customerId).FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            vehicle.ChangeBrand(newBrand);
        }

        public void ChangeModel(Guid customerId, string plate, string newModel)
        {
            var vehicle = GetByCustomerId(customerId).FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            vehicle.ChangeModel(newModel);
        }

        public void ChangeYear(Guid customerId, string plate, int newYear)
        {
            var vehicle = GetByCustomerId(customerId).FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            vehicle.ChangeYear(newYear);
        }

        public void ChangeVehicleType(Guid customerId, string plate, VehicleType type)
        {
            var vehicle = GetByCustomerId(customerId).FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            vehicle.ChangeType(type);
        }

        // Remove a vehicle from a customer
        public void Remove(Guid customerId, string plate)
        {
            var customer = Database.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null) throw new KeyNotFoundException("Customer not found.");

            var vehicle = customer.Vehicles.FirstOrDefault(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase));
            if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

            customer.Vehicles.Remove(vehicle);
        }

        // List all vehicles in the system
        public IReadOnlyList<Vehicle> GetAll()
        {
            return Database.Customers.SelectMany(c => c.Vehicles).ToList().AsReadOnly();
        }
    }
}
