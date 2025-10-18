using System.Collections.Generic;

namespace PruebaC_sharp_IsaiAriza.Models
{
    public static class Database
    {
        // Static lists acting as in-memory "database"
        public static List<Customer> Customers { get; set; } = new List<Customer>();
        public static List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
        public static List<Inspector> Inspectors { get; set; } = new List<Inspector>();
        public static List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}