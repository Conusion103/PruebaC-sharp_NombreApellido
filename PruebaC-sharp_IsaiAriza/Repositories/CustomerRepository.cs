using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Interfaces;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        // Get all customers (read-only)
        public IReadOnlyList<Customer> GetAll()
        {
            return Database.Customers.AsReadOnly();
        }

        // Add a new customer (no validations here)
        public void Add(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            Database.Customers.Add(customer);
        }

        // Get customer by Id
        public Customer? GetById(Guid id)
        {
            return Database.Customers.FirstOrDefault(c => c.Id == id);
        }

        // Get customer by Document
        public Customer? GetByDocument(string document)
        {
            return Database.Customers
                .FirstOrDefault(c => c.Document.Equals(document, StringComparison.OrdinalIgnoreCase));
        }

        // --- Methods to modify attributes (direct, no validation) ---

        public void ChangeName(Guid customerId, string newName)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.ChangeName(newName);
        }

        public void ChangeDocument(Guid customerId, string newDocument)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.ChangeDocument(newDocument);
        }

        public void ChangePhone(Guid customerId, string newPhone)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.ChangePhone(newPhone);
        }

        public void ChangeEmail(Guid customerId, string newEmail)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.ChangeEmail(newEmail);
        }

        public void ChangeAddress(Guid customerId, string newAddress)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.ChangeAddress(newAddress);
        }

        // Remove customer
        public void Remove(Guid id)
        {
            var customer = GetById(id) ?? throw new KeyNotFoundException("Customer not found.");
            Database.Customers.Remove(customer);
        }

        // Get all vehicles of a customer (read-only)
        public IReadOnlyList<Vehicle> GetVehicles(Guid customerId)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            return customer.Vehicles.AsReadOnly();
        }

        // Add vehicle to a customer
        public void AddVehicle(Guid customerId, Vehicle vehicle)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.Vehicles.Add(vehicle);
        }

        // Remove vehicle from a customer
        public void RemoveVehicle(Guid customerId, Vehicle vehicle)
        {
            var customer = GetById(customerId) ?? throw new KeyNotFoundException("Customer not found.");
            customer.Vehicles.Remove(vehicle);
        }
    }
}


