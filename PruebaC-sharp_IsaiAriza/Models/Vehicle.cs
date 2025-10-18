namespace PruebaC_sharp_IsaiAriza.Models;

// Type of vehicle
public enum VehicleType
{
    Car,
    Motorcycle,
    Truck
}

public class Vehicle
{
    public Guid Id { get; private set; }
    public string Plate { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public VehicleType Type { get; private set; }

    // Reference to the customer who owns the vehicle
    public Guid CustomerId { get; private set; }

    public Vehicle(string plate, string brand, string model, int year, VehicleType type, Guid customerId)
    {
        Id = Guid.NewGuid();
        Plate = plate;
        Brand = brand;
        Model = model;
        Year = year;
        Type = type;
        CustomerId = customerId;
    }

    // Methods to modify attributes
    public void ChangePlate(string plate)
    {
        Plate = plate;
    }

    public void ChangeBrand(string brand)
    {
        Brand = brand;
    }

    public void ChangeModel(string model)
    {
        Model = model;
    }

    public void ChangeYear(int year)
    {
        Year = year;
    }

    public void ChangeType(VehicleType type)
    {
        Type = type;
    }

    public override string ToString()
    {
        return $"{Plate} - {Brand} {Model} ({Year}) - Type: {Type}";
    }
}