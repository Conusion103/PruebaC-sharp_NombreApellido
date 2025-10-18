using System;
using System.Collections.Generic;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Interfaces
{
    public interface ICustomerRepository
    {
        // Get all customers
        IReadOnlyList<Customer> GetAll();

        // Get customer by Id
        Customer? GetById(Guid id);

        // Get customer by document
        Customer? GetByDocument(string document);

        // Add a new customer
        void Add(Customer customer);

        // Remove a customer
        void Remove(Guid id);

        // --- Methods to modify attributes ---
        void ChangeName(Guid customerId, string newName);
        void ChangeDocument(Guid customerId, string newDocument);
        void ChangePhone(Guid customerId, string newPhone);
        void ChangeEmail(Guid customerId, string newEmail);
        void ChangeAddress(Guid customerId, string newAddress);

        // Vehicles
        IReadOnlyList<Vehicle> GetVehicles(Guid customerId);
        void AddVehicle(Guid customerId, Vehicle vehicle);
        void RemoveVehicle(Guid customerId, Vehicle vehicle);
    }
}