using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using PruebaC_sharp_IsaiAriza.Models;
using PruebaC_sharp_IsaiAriza.Repositories;

namespace PruebaC_sharp_IsaiAriza.Utils
{
    public static class AppointmentMenu
    {
        private static readonly AppointmentRepository _appointmentRepo = new AppointmentRepository();
        private static readonly VehicleRepository _vehicleRepo = new VehicleRepository();
        private static readonly InspectorRepository _inspectorRepo = new InspectorRepository();
        private static readonly CustomerRepository _customerRepo = new CustomerRepository();

        private static readonly List<EmailLog> _emailLogs = new();

        public static void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestión de Citas de Tecnomecánica ===");
                Console.WriteLine("1. Agendar cita");
                Console.WriteLine("2. Cancelar cita");
                Console.WriteLine("3. Marcar cita como completada");
                Console.WriteLine("4. Listar citas por cliente");
                Console.WriteLine("5. Listar citas por vehículo");
                Console.WriteLine("6. Listar citas por inspector");
                Console.WriteLine("7. Ver historial de envíos de correos");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1": ScheduleAppointment(); break;
                    case "2": CancelAppointment(); break;
                    case "3": CompleteAppointment(); break;
                    case "4": ListAppointmentsByCustomer(); break;
                    case "5": ListAppointmentsByVehicle(); break;
                    case "6": ListAppointmentsByInspector(); break;
                    case "7": ShowEmailLog(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opción inválida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ScheduleAppointment()
        {
            Console.Clear();
            Console.WriteLine("--- Agendar cita ---");

            var customerId = SelectCustomer();
            if (customerId == Guid.Empty) return;

            var vehicles = _vehicleRepo.GetByCustomerId(customerId);
            if (!vehicles.Any())
            {
                Console.WriteLine("El cliente no tiene vehículos registrados.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Seleccione vehículo:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {vehicles[i].Plate} - {vehicles[i].Brand} {vehicles[i].Model} ({vehicles[i].Year})");
            }
            if (!int.TryParse(Console.ReadLine(), out int vehicleIndex) || vehicleIndex < 1 || vehicleIndex > vehicles.Count)
            {
                Console.WriteLine("Selección inválida.");
                Console.ReadKey();
                return;
            }
            var selectedVehicle = vehicles[vehicleIndex - 1];

            var inspectors = _inspectorRepo.GetAll();
            Console.WriteLine("Seleccione inspector:");
            for (int i = 0; i < inspectors.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inspectors[i].Name} - Tipo: {inspectors[i].Type}");
            }
            if (!int.TryParse(Console.ReadLine(), out int inspectorIndex) || inspectorIndex < 1 || inspectorIndex > inspectors.Count)
            {
                Console.WriteLine("Selección inválida.");
                Console.ReadKey();
                return;
            }
            var selectedInspector = inspectors[inspectorIndex - 1];

            if (!IsInspectorCompatibleWithVehicle(selectedInspector.Type, selectedVehicle.Type))
            {
                Console.WriteLine("El inspector no es compatible con el tipo de vehículo seleccionado.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese fecha y hora de la cita (formato: yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime appointmentDate))
            {
                Console.WriteLine("Fecha/hora inválida.");
                Console.ReadKey();
                return;
            }

            var conflictingInspector = _appointmentRepo.GetByInspectorId(selectedInspector.Id)
                .Any(a => a.Date == appointmentDate && a.Status == AppointmentStatus.Scheduled);
            var conflictingVehicle = _appointmentRepo.GetByVehicleId(selectedVehicle.Id)
                .Any(a => a.Date == appointmentDate && a.Status == AppointmentStatus.Scheduled);

            if (conflictingInspector)
            {
                Console.WriteLine("El inspector ya tiene una cita agendada en ese horario.");
                Console.ReadKey();
                return;
            }
            if (conflictingVehicle)
            {
                Console.WriteLine("El vehículo ya tiene una cita agendada en ese horario.");
                Console.ReadKey();
                return;
            }

            var appointment = new Appointment(selectedVehicle.Id, selectedInspector.Id, appointmentDate);
            _appointmentRepo.Add(appointment);

            bool emailSent = SendConfirmationEmail(customerId, appointment, selectedVehicle, selectedInspector);

            _emailLogs.Add(new EmailLog
            {
                AppointmentId = appointment.Id,
                Sent = emailSent,
                Timestamp = DateTime.Now,
                CustomerId = customerId
            });

            Console.WriteLine(emailSent ? "Cita agendada y correo enviado exitosamente." : "Cita agendada pero falló el envío de correo.");
            Console.ReadKey();
        }

        private static void CancelAppointment()
        {
            Console.Clear();
            Console.WriteLine("--- Cancelar cita ---");
            var appointment = SelectAppointment();
            if (appointment == null) return;

            appointment.Cancel();
            _appointmentRepo.Update(appointment);
            Console.WriteLine("Cita cancelada exitosamente.");
            Console.ReadKey();
        }

        private static void CompleteAppointment()
        {
            Console.Clear();
            Console.WriteLine("--- Marcar cita como completada ---");
            var appointment = SelectAppointment();
            if (appointment == null) return;

            appointment.MarkAsCompleted();
            _appointmentRepo.Update(appointment);
            Console.WriteLine("Cita marcada como completada.");
            Console.ReadKey();
        }

        private static void ListAppointmentsByCustomer()
        {
            Console.Clear();
            Console.WriteLine("--- Listar citas por cliente ---");
            var customerId = SelectCustomer();
            if (customerId == Guid.Empty) return;

            var customerVehicles = _vehicleRepo.GetByCustomerId(customerId);
            var appointments = _appointmentRepo.GetByCustomer(customerId, customerVehicles);

            if (!appointments.Any())
            {
                Console.WriteLine("No hay citas para este cliente.");
            }
            else
            {
                foreach (var a in appointments)
                {
                    Console.WriteLine(a);
                }
            }
            Console.ReadKey();
        }

        private static void ListAppointmentsByVehicle()
        {
            Console.Clear();
            Console.WriteLine("--- Listar citas por vehículo ---");
            Console.Write("Ingrese placa del vehículo: ");
            var plate = Console.ReadLine()?.Trim();

            var vehicle = _vehicleRepo.GetByPlate(plate);
            if (vehicle == null)
            {
                Console.WriteLine("Vehículo no encontrado.");
                Console.ReadKey();
                return;
            }

            var appointments = _appointmentRepo.GetByVehicleId(vehicle.Id);
            if (!appointments.Any())
            {
                Console.WriteLine("No hay citas para este vehículo.");
            }
            else
            {
                foreach (var a in appointments)
                {
                    Console.WriteLine(a);
                }
            }
            Console.ReadKey();
        }

        private static void ListAppointmentsByInspector()
        {
            Console.Clear();
            Console.WriteLine("--- Listar citas por inspector ---");
            Console.Write("Ingrese Id del inspector: ");
            var input = Console.ReadLine();

            if (!Guid.TryParse(input, out Guid inspectorId))
            {
                Console.WriteLine("Id inválido.");
                Console.ReadKey();
                return;
            }

            var appointments = _appointmentRepo.GetByInspectorId(inspectorId);
            if (!appointments.Any())
            {
                Console.WriteLine("No hay citas para este inspector.");
            }
            else
            {
                foreach (var a in appointments)
                {
                    Console.WriteLine(a);
                }
            }
            Console.ReadKey();
        }

        private static void ShowEmailLog()
        {
            Console.Clear();
            Console.WriteLine("--- Historial de envíos de correos ---");

            if (!_emailLogs.Any())
            {
                Console.WriteLine("No hay registros de correo.");
            }
            else
            {
                foreach (var log in _emailLogs)
                {
                    Console.WriteLine($"Cita: {log.AppointmentId} | Cliente: {log.CustomerId} | Enviado: {log.Sent} | Fecha: {log.Timestamp}");
                }
            }
            Console.ReadKey();
        }

        private static Guid SelectCustomer()
        {
            var customers = _customerRepo.GetAll();
            if (!customers.Any())
            {
                Console.WriteLine("No hay clientes registrados.");
                Console.ReadKey();
                return Guid.Empty;
            }

            Console.WriteLine("Seleccione cliente:");
            for (int i = 0; i < customers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {customers[i].Name} ({customers[i].Id})");
            }

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > customers.Count)
            {
                Console.WriteLine("Selección inválida.");
                Console.ReadKey();
                return Guid.Empty;
            }
            return customers[index - 1].Id;
        }

        private static Appointment? SelectAppointment()
        {
            var appointments = _appointmentRepo.GetAll()
                .Where(a => a.Status == AppointmentStatus.Scheduled)
                .ToList();

            if (!appointments.Any())
            {
                Console.WriteLine("No hay citas programadas.");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine("Seleccione cita:");
            for (int i = 0; i < appointments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {appointments[i]}");
            }

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > appointments.Count)
            {
                Console.WriteLine("Selección inválida.");
                Console.ReadKey();
                return null;
            }
            return appointments[index - 1];
        }

        private static bool IsInspectorCompatibleWithVehicle(InspectionType inspectorType, VehicleType vehicleType)
        {
            return inspectorType switch
            {
                InspectionType.Motorcycle => vehicleType == VehicleType.Motorcycle,
                InspectionType.Light => vehicleType == VehicleType.Car,
                InspectionType.Heavy => vehicleType == VehicleType.Truck,
                _ => false,
            };
        }

        private static bool SendConfirmationEmail(Guid customerId, Appointment appointment, Vehicle vehicle, Inspector inspector)
        {
            var customer = _customerRepo.GetById(customerId);
            if (customer == null || string.IsNullOrEmpty(customer.Email))
            {
                Console.WriteLine("Cliente sin correo registrado.");
                return false;
            }

            // Configuración SMTP - Cambia aquí por tus datos
            string fromEmail = "------";              // Tu correo
            string fromPassword = "-----"; // Contraseña o app password
            string smtpHost = "smtp.gmail.com";                    // Gmail SMTP
            int smtpPort = 587;
            bool enableSsl = true;

            string subject = "Confirmación de cita de revisión técnica";
            string body = $"Hola {customer.Name},\n\n" +
                          $"Su cita para la revisión técnica del vehículo {vehicle.Plate} ({vehicle.Brand} {vehicle.Model}) " +
                          $"quedó agendada para el día {appointment.Date:yyyy-MM-dd HH:mm}.\n" +
                          $"Inspector asignado: {inspector.Name}\n\n" +
                          "Gracias por confiar en Tecnomecánica.";

            return EmailSender.SendEmail(smtpHost, smtpPort, enableSsl, fromEmail, fromPassword, customer.Email, subject, body);
        }

        private class EmailLog
        {
            public Guid AppointmentId { get; set; }
            public Guid CustomerId { get; set; }
            public bool Sent { get; set; }
            public DateTime Timestamp { get; set; }
        }
    }

    public static class EmailSender
    {
        public static bool SendEmail(
            string smtpHost,
            int smtpPort,
            bool enableSsl,
            string fromEmail,
            string fromPassword,
            string toEmail,
            string subject,
            string body)
        {
            try
            {
                var fromAddress = new MailAddress(fromEmail);
                var toAddress = new MailAddress(toEmail);

                using (var smtp = new SmtpClient
                {
                    Host = smtpHost,
                    Port = smtpPort,
                    EnableSsl = enableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail, fromPassword)
                })
                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando correo: {ex.Message}");
                return false;
            }
        }
    }
}
