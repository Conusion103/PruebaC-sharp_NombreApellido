using System;
using System.Collections.Generic;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;

namespace PruebaC_sharp_IsaiAriza.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository;
        private readonly PersonService _personService;

        public CustomerService(CustomerRepository repository, PersonService personService)
        {
            _repository = repository;
            _personService = personService;
        }

        // Create a new customer after validating
        public void CreateCustomer(DocumentType docType, string document, string name, string phone, string email, string address)
        {
            // Validate inputs
            _personService.ValidateDocument(docType, document);
            _personService.ValidateName(name);
            _personService.ValidatePhone(phone);
            _personService.ValidateEmail(email);
            _personService.ValidateAddress(address);

            // Check for duplicates by document
            if (_repository.GetByDocument(document) != null)
                throw new InvalidOperationException("A customer with this document already exists.");

            var customer = new Customer(docType, document, name, phone, email, address);

            _repository.Add(customer);
        }

        // Update existing customer attributes
        public void UpdateCustomerName(Guid customerId, string newName)
        {
            _personService.ValidateName(newName);
            _repository.ChangeName(customerId, newName);
        }

        public void UpdateCustomerDocument(Guid customerId, DocumentType docType, string newDocument)
        {
            _personService.ValidateDocument(docType, newDocument);

            // Check duplicates
            var existing = _repository.GetByDocument(newDocument);
            if (existing != null && existing.Id != customerId)
                throw new InvalidOperationException("Another customer with this document already exists.");

            var customer = _repository.GetById(customerId);
            if (customer == null)
                throw new KeyNotFoundException("Customer not found.");

            customer.ChangeDocument(newDocument);
            customer.ChangeDocumentType(docType);
        }

        public void UpdateCustomerPhone(Guid customerId, string newPhone)
        {
            _personService.ValidatePhone(newPhone);
            _repository.ChangePhone(customerId, newPhone);
        }

        public void UpdateCustomerEmail(Guid customerId, string newEmail)
        {
            _personService.ValidateEmail(newEmail);
            _repository.ChangeEmail(customerId, newEmail);
        }

        public void UpdateCustomerAddress(Guid customerId, string newAddress)
        {
            _personService.ValidateAddress(newAddress);
            _repository.ChangeAddress(customerId, newAddress);
        }

        // Get all customers
        public IReadOnlyList<Customer> GetAllCustomers()
        {
            return _repository.GetAll();
        }

        // Get a customer by Id
        public Customer? GetCustomerById(Guid customerId)
        {
            return _repository.GetById(customerId);
        }

        // Get all vehicles of a customer
        public IReadOnlyList<Vehicle> GetCustomerVehicles(Guid customerId)
        {
            return _repository.GetVehicles(customerId);
        }

        // Add a vehicle to a customer
        public void AddVehicleToCustomer(Guid customerId, Vehicle vehicle)
        {
            if (vehicle == null) throw new ArgumentNullException(nameof(vehicle));

            // Optional: add validations for vehicle here

            _repository.AddVehicle(customerId, vehicle);
        }

        // Remove a vehicle from a customer
        public void RemoveVehicleFromCustomer(Guid customerId, Vehicle vehicle)
        {
            if (vehicle == null) throw new ArgumentNullException(nameof(vehicle));

            _repository.RemoveVehicle(customerId, vehicle);
        }
    }
}


