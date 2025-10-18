namespace PruebaC_sharp_IsaiAriza.Models;

// Appointment status
public enum AppointmentStatus
{
    Scheduled,
    Completed,
    Canceled
}

// Technical inspection appointment
public class Appointment
{
    public Guid Id { get; private set; }
    public Guid VehicleId { get; private set; }
    public Guid InspectorId { get; private set; }
    public DateTime Date { get; private set; }
    public AppointmentStatus Status { get; private set; }

    public Appointment(Guid vehicleId, Guid inspectorId, DateTime date)
    {
        Id = Guid.NewGuid();
        VehicleId = vehicleId;
        InspectorId = inspectorId;
        Date = date;
        Status = AppointmentStatus.Scheduled;
    }

    public void ChangeDate(DateTime newDate)
    {
        Date = newDate;
    }

    public void MarkAsCompleted()
    {
        Status = AppointmentStatus.Completed;
    }

    public void Cancel()
    {
        Status = AppointmentStatus.Canceled;
    }

    public override string ToString()
    {
        return $"Appointment: {Id} | Vehicle: {VehicleId} | Inspector: {InspectorId} | Date: {Date} | Status: {Status}";
    }
}