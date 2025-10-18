using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Interfaces
{
    public interface IVehicleRepository
    {
        // Add a new vehicle to a customer
        void Add(Guid customerId, Vehicle vehicle);

        // Get a vehicle by its plate
        Vehicle? GetByPlate(string plate);

        // Get all vehicles of a customer
        IReadOnlyList<Vehicle> GetByCustomerId(Guid customerId);

        // Update vehicle attributes
        void ChangePlate(Guid customerId, string oldPlate, string newPlate);
        void ChangeBrand(Guid customerId, string plate, string newBrand);
        void ChangeModel(Guid customerId, string plate, string newModel);
        void ChangeYear(Guid customerId, string plate, int newYear);
        void ChangeVehicleType(Guid customerId, string plate, VehicleType type);

        // Remove a vehicle from a customer
        void Remove(Guid customerId, string plate);

        // List all vehicles
        IReadOnlyList<Vehicle> GetAll();
    }
}