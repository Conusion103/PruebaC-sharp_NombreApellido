using System;
using System.Collections.Generic;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Interfaces
{
    public interface IInspectorRepository
    {
        // Add a new inspector
        void Add(Inspector inspector);

        // Get inspector by Id
        Inspector? GetById(Guid inspectorId);

        // Get inspector by Document
        Inspector? GetByDocument(string document);

        // List all inspectors
        IReadOnlyList<Inspector> GetAll();

        // Update inspector's attributes (direct access)
        void ChangeName(Guid inspectorId, string newName);
        void ChangeDocument(Guid inspectorId, string newDocument);
        void ChangeDocumentType(Guid inspectorId, DocumentType docType);
        void ChangePhone(Guid inspectorId, string newPhone);
        void ChangeEmail(Guid inspectorId, string newEmail);
        void ChangeAddress(Guid inspectorId, string newAddress);
        void ChangeInspectionType(Guid inspectorId, InspectionType type);

        // Remove inspector
        void Remove(Guid inspectorId);
    }
}