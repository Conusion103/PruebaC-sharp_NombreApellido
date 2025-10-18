using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;

namespace PruebaC_sharp_IsaiAriza.Services
{
    public class VehicleService
    {
        private readonly VehicleRepository _repository;

        public VehicleService(VehicleRepository repository)
        {
            _repository = repository;
        }

        // --- Create a new vehicle for a customer ---
        public void CreateVehicle(Guid customerId, string plate, string brand, string model, int year, VehicleType type)
        {
            ValidatePlate(plate);
            ValidateYear(year);

            // Check duplicate plate globally
            if (_repository.GetAll().Any(v => v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A vehicle with this plate already exists.");

            var vehicle = new Vehicle(plate, brand, model, year, type, customerId);
            _repository.Add(customerId, vehicle);
        }

        // --- Update vehicle attributes ---
        public void UpdateVehiclePlate(Guid customerId, string oldPlate, string newPlate)
        {
            ValidatePlate(newPlate);

            // Check duplicate plate excluding current vehicle
            if (_repository.GetAll()
                .Any(v => v.Plate.Equals(newPlate, StringComparison.OrdinalIgnoreCase) && v.CustomerId != customerId))
            {
                throw new InvalidOperationException("A vehicle with this plate already exists.");
            }

            _repository.ChangePlate(customerId, oldPlate, newPlate);
        }

        public void UpdateVehicleBrand(Guid customerId, string plate, string newBrand)
        {
            _repository.ChangeBrand(customerId, plate, newBrand);
        }

        public void UpdateVehicleModel(Guid customerId, string plate, string newModel)
        {
            _repository.ChangeModel(customerId, plate, newModel);
        }

        public void UpdateVehicleYear(Guid customerId, string plate, int newYear)
        {
            ValidateYear(newYear);
            _repository.ChangeYear(customerId, plate, newYear);
        }

        public void UpdateVehicleType(Guid customerId, string plate, VehicleType type)
        {
            _repository.ChangeVehicleType(customerId, plate, type);
        }

        // --- Remove vehicle ---
        public void RemoveVehicle(Guid customerId, string plate)
        {
            _repository.Remove(customerId, plate);
        }

        // --- Get all vehicles of a customer ---
        public IReadOnlyList<Vehicle> GetCustomerVehicles(Guid customerId)
        {
            return _repository.GetByCustomerId(customerId);
        }

        // --- Get all vehicles in the system ---
        public IReadOnlyList<Vehicle> GetAllVehicles()
        {
            return _repository.GetAll();
        }

        // --- Validation methods ---
        private void ValidatePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate))
                throw new ArgumentException("Plate cannot be empty.");

            // Optional: add regex to validate plate format
        }

        private void ValidateYear(int year)
        {
            int currentYear = DateTime.Now.Year;
            if (year < 1900 || year > currentYear + 1)
                throw new ArgumentException("Year is not valid.");
        }
    }
}


