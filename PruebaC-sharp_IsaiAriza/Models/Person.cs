using System;
using PruebaC_sharp_IsaiAriza.Interfaces;

namespace PruebaC_sharp_IsaiAriza.Models
{
    // Enum for document type
    public enum DocumentType
    {
        CC,        // Cédula de ciudadanía
        CE,        // Cédula de extranjería
        NIT,       // Número de identificación tributaria
        Passport   // Pasaporte
    }

    // Base class representing a person with common attributes
    public abstract class Person : IPerson
    {
        // Unique system identifier
        public Guid Id { get; protected set; }

        // Type of identification document
        public DocumentType DocumentType { get; protected set; }

        // National identification document
        public string Document { get; protected set; }

        // Full name of the person
        public string Name { get; protected set; }

        // Contact phone number
        public string Phone { get; protected set; }

        // Email address
        public string Email { get; protected set; }

        // Physical address
        public string Address { get; protected set; }

        protected Person(
            DocumentType documentType,
            string document,
            string name,
            string phone,
            string email,
            string address)
        {
            Id = Guid.NewGuid(); // Auto-generate unique ID
            DocumentType = documentType;
            Document = document;
            Name = name;
            Phone = phone;
            Email = email;
            Address = address;
        }

        // Method to display basic info (can be overridden)
        public virtual string GetInfo()
        {
            return $"{Id} {Name} - {DocumentType}: {Document} - Phone: {Phone}";
        }

        // --- Accessor methods to change attributes ---
        public void ChangeDocumentType(DocumentType documentType)
        {
            DocumentType = documentType;
        }

        public void ChangeDocument(string document)
        {
            Document = document;
        }

        public void ChangeName(string name)
        {
            Name = name;
        }

        public void ChangePhone(string phone)
        {
            Phone = phone;
        }

        public void ChangeEmail(string email)
        {
            Email = email;
        }

        public void ChangeAddress(string address)
        {
            Address = address;
        }
    }
}
