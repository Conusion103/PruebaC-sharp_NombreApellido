using System;
using System.Collections.Generic;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;

namespace PruebaC_sharp_IsaiAriza.Services
{
    public class InspectorService
    {
        private readonly InspectorRepository _repository;
        private readonly PersonService _personService;

        public InspectorService(InspectorRepository repository, PersonService personService)
        {
            _repository = repository;
            _personService = personService;
        }

        // Create a new inspector after validation
        public void CreateInspector(DocumentType docType, string document, string name, string phone, string email, string address, InspectionType type)
        {
            // Validate inputs
            _personService.ValidateDocument(docType, document);
            _personService.ValidateName(name);
            _personService.ValidatePhone(phone);
            _personService.ValidateEmail(email);
            _personService.ValidateAddress(address);

            // Check for duplicates
            if (_repository.GetByDocument(document) != null)
                throw new InvalidOperationException("An inspector with this document already exists.");

            var inspector = new Inspector(docType, document, name, phone, email, address, type);

            _repository.Add(inspector);
        }

        // Update inspector's attributes
        public void UpdateInspectorName(Guid inspectorId, string newName)
        {
            _personService.ValidateName(newName);
            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeName(newName);
        }

        public void UpdateInspectorDocument(Guid inspectorId, DocumentType docType, string newDocument)
        {
            _personService.ValidateDocument(docType, newDocument);

            var existing = _repository.GetByDocument(newDocument);
            if (existing != null && existing.Id != inspectorId)
                throw new InvalidOperationException("Another inspector with this document already exists.");

            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeDocument(newDocument);
            inspector.ChangeDocumentType(docType);
        }

        public void UpdateInspectorPhone(Guid inspectorId, string newPhone)
        {
            _personService.ValidatePhone(newPhone);
            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangePhone(newPhone);
        }

        public void UpdateInspectorEmail(Guid inspectorId, string newEmail)
        {
            _personService.ValidateEmail(newEmail);
            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeEmail(newEmail);
        }

        public void UpdateInspectorAddress(Guid inspectorId, string newAddress)
        {
            _personService.ValidateAddress(newAddress);
            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeAddress(newAddress);
        }

        public void UpdateInspectorType(Guid inspectorId, InspectionType type)
        {
            var inspector = _repository.GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeInspectionType(type);
        }

        // Get all inspectors
        public IReadOnlyList<Inspector> GetAllInspectors()
        {
            return _repository.GetAll();
        }

        // Get inspector by Id
        public Inspector? GetInspectorById(Guid inspectorId)
        {
            return _repository.GetById(inspectorId);
        }
    }
}

