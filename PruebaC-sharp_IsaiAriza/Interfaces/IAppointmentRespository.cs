using System;
using System.Collections.Generic;
using PruebaC_sharp_IsaiAriza.Models;

namespace PruebaC_sharp_IsaiAriza.Interfaces
{
    public interface IAppointmentRepository
    {
        // Add a new appointment
        void Add(Appointment appointment);

        // Get an appointment by its ID
        Appointment? GetById(Guid appointmentId);

        // Update an existing appointment
        void Update(Appointment appointment);

        // Remove an appointment
        void Remove(Guid appointmentId);

        // Get all appointments
        IReadOnlyList<Appointment> GetAll();
        

        // Get appointments by vehicle
        IReadOnlyList<Appointment> GetByVehicleId(Guid vehicleId);

        // Get appointments by inspector
        IReadOnlyList<Appointment> GetByInspectorId(Guid inspectorId);

        // Get appointments by date (for scheduling conflict validation)
        IReadOnlyList<Appointment> GetByDate(DateTime date);
    }
}