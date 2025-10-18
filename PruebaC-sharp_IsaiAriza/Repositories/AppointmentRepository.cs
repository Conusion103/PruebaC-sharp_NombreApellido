using System;
using System.Collections.Generic;
using System.Linq;
using PruebaC_sharp_IsaiAriza.Interfaces;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        // Expose read-only list of appointments
        public IReadOnlyList<Appointment> Appointments => Database.Appointments.AsReadOnly();

        // Add a new appointment
        public void Add(Appointment appointment)
        {
            if (appointment == null)
                throw new ArgumentNullException(nameof(appointment));

            Database.Appointments.Add(appointment);
        }

        // Get appointment by Id
        public Appointment? GetById(Guid id)
        {
            return Database.Appointments.FirstOrDefault(a => a.Id == id);
        }

        // Update an existing appointment
        public void Update(Appointment appointment)
        {
            var existing = GetById(appointment.Id);
            if (existing == null)
                throw new KeyNotFoundException("Appointment not found.");

            var index = Database.Appointments.IndexOf(existing);
            Database.Appointments[index] = appointment;
        }

        // Remove an appointment
        public void Remove(Guid id)
        {
            var appointment = GetById(id);
            if (appointment == null)
                throw new KeyNotFoundException("Appointment not found.");

            Database.Appointments.Remove(appointment);
        }

        // Get all appointments
        public IReadOnlyList<Appointment> GetAll()
        {
            return Database.Appointments.AsReadOnly();
        }

        // Get appointments by vehicle Id
        public IReadOnlyList<Appointment> GetByVehicleId(Guid vehicleId)
        {
            return Database.Appointments
                .Where(a => a.VehicleId == vehicleId)
                .ToList()
                .AsReadOnly();
        }

        // Get appointments by inspector Id
        public IReadOnlyList<Appointment> GetByInspectorId(Guid inspectorId)
        {
            return Database.Appointments
                .Where(a => a.InspectorId == inspectorId)
                .ToList()
                .AsReadOnly();
        }

        // Get appointments by date
        public IReadOnlyList<Appointment> GetByDate(DateTime date)
        {
            return Database.Appointments
                .Where(a => a.Date.Date == date.Date)
                .ToList()
                .AsReadOnly();
        }

        // Get appointments by customer (requires customer's vehicle list)
        public IReadOnlyList<Appointment> GetByCustomer(Guid customerId, IReadOnlyList<Vehicle> customerVehicles)
        {
            var vehicleIds = customerVehicles.Select(v => v.Id).ToHashSet();
            return Database.Appointments
                .Where(a => vehicleIds.Contains(a.VehicleId))
                .ToList()
                .AsReadOnly();
        }
    }
}


