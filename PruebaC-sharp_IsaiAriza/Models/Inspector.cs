using System;

namespace PruebaC_sharp_IsaiAriza.Models
{
    // Type of inspection performed by the inspector
    public enum InspectionType
    {
        Light,        // For light vehicles
        Heavy,        // For heavy vehicles
        Motorcycle    // For motorcycles
    }

    // Technical inspector class inheriting from Person
    public class Inspector : Person
    {
        // Type of inspection this inspector can perform
        public InspectionType Type { get; private set; }

        public Inspector(
            DocumentType documentType,
            string document,
            string name,
            string phone,
            string email,
            string address,
            InspectionType type)
            : base(documentType, document, name, phone, email, address)
        {
            Type = type;
        }

        // Accessor to change the inspection type
        public void ChangeInspectionType(InspectionType type)
        {
            Type = type;
        }

        // Override to include inspection type info
        public override string GetInfo()
        {
            return $"{base.GetInfo()} - Inspection Type: {Type}";
        }
    }
}