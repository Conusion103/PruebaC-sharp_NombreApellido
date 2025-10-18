using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Interfaces;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Repositories
{
    public class InspectorRepository : IInspectorRepository
    {
        // Read-only access to inspectors
        public IReadOnlyList<Inspector> Inspectors => Database.Inspectors.AsReadOnly();

        // Add a new inspector
        public void Add(Inspector inspector)
        {
            if (inspector == null)
                throw new ArgumentNullException(nameof(inspector));

            Database.Inspectors.Add(inspector);
        }

        // Get inspector by Id
        public Inspector? GetById(Guid inspectorId)
        {
            return Database.Inspectors.FirstOrDefault(i => i.Id == inspectorId);
        }

        // Get inspector by document
        public Inspector? GetByDocument(string document)
        {
            return Database.Inspectors
                .FirstOrDefault(i => i.Document.Equals(document, StringComparison.OrdinalIgnoreCase));
        }

        // List all inspectors
        public IReadOnlyList<Inspector> GetAll()
        {
            return Database.Inspectors.AsReadOnly();
        }

        // Update inspector attributes
        public void ChangeName(Guid inspectorId, string newName)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeName(newName);
        }

        public void ChangeDocument(Guid inspectorId, string newDocument)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeDocument(newDocument);
        }

        public void ChangeDocumentType(Guid inspectorId, DocumentType docType)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeDocumentType(docType);
        }

        public void ChangePhone(Guid inspectorId, string newPhone)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangePhone(newPhone);
        }

        public void ChangeEmail(Guid inspectorId, string newEmail)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeEmail(newEmail);
        }

        public void ChangeAddress(Guid inspectorId, string newAddress)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeAddress(newAddress);
        }

        public void ChangeInspectionType(Guid inspectorId, InspectionType type)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            inspector.ChangeInspectionType(type);
        }

        // Remove inspector
        public void Remove(Guid inspectorId)
        {
            var inspector = GetById(inspectorId) ?? throw new KeyNotFoundException("Inspector not found.");
            Database.Inspectors.Remove(inspector);
        }
    }
}
