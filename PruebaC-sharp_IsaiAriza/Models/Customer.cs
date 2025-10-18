using System;
using System.Collections.Generic;

namespace PruebaC_sharp_IsaiAriza.Models
{
    public class Customer : Person
    {
        // List of vehicles associated with the customer
        public List<Vehicle> Vehicles { get; set; }

        public Customer(
            DocumentType documentType,
            string document,
            string name,
            string phone,
            string email,
            string address) 
            : base(documentType, document, name, phone, email, address)
        {
            Vehicles = new List<Vehicle>(); // Start empty, can be filled later
        }
    }
}