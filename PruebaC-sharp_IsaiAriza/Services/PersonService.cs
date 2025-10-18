using System.Text.RegularExpressions;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Services
{
    public class PersonService
    {
        // Validate document type and document value
        public void ValidateDocument(DocumentType type, string document)
        {
            if (string.IsNullOrWhiteSpace(document))
                throw new ArgumentException("Document cannot be empty.");

            // Optional: validate length depending on type
            switch (type)
            {
                case DocumentType.CC:
                case DocumentType.CE:
                    if (!Regex.IsMatch(document, @"^\d{6,12}$"))
                        throw new ArgumentException($"{type} must be numeric and between 6 and 12 digits.");
                    break;
                case DocumentType.NIT:
                    if (!Regex.IsMatch(document, @"^\d{9,12}$"))
                        throw new ArgumentException("NIT must be numeric and between 9 and 12 digits.");
                    break;
                case DocumentType.Passport:
                    if (document.Length < 6 || document.Length > 20)
                        throw new ArgumentException("Passport must be between 6 and 20 characters.");
                    break;
                default:
                    throw new ArgumentException("Unknown document type.");
            }
        }

        // Validate name
        public void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.");
        }

        // Validate phone (only digits, min 7, max 15)
        public void ValidatePhone(string phone)
        {
            if (!Regex.IsMatch(phone, @"^\d{7,15}$"))
                throw new ArgumentException("Phone must be numeric and between 7 and 15 digits.");
        }

        // Validate email
        public void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Email is not valid.");
        }

        // Validate address
        public void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be empty.");
        }

        // Validate all Person attributes at once
        public void ValidatePerson(Person personRepository)
        {
            if (personRepository == null) throw new ArgumentNullException(nameof(personRepository));

            ValidateDocument(personRepository.DocumentType, personRepository.Document);
            ValidateName(personRepository.Name);
            ValidatePhone(personRepository.Phone);
            ValidateEmail(personRepository.Email);
            ValidateAddress(personRepository.Address);
        }
    }
}
