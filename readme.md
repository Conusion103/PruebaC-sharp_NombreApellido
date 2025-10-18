# 🚗 Tecnomechanical Appointment Management System

A console-based appointment scheduling system built with **.NET 8**, enabling customers to book vehicle inspections, and receive **real-time email confirmations** via SMTP.

> **Developer:** Isai Ariza  
> **Clan:** Caimán  
> **GitHub Repository:** [Conusion103/PruebaC-sharp_NombreApellido](https://github.com/Conusion103/PruebaC-sharp_NombreApellido)

---

## 📖 Table of Contents

- [📖 Table of Contents](#-table-of-contents)
- [📦 Project Overview](#-project-overview)
- [🧠 Features](#-features)
- [🧱 Architecture](#-architecture)
- [🚀 Getting Started](#-getting-started)
- [📤 Email Configuration](#-email-configuration)
  - [Gmail](#gmail)
  - [Outlook / Hotmail](#outlook--hotmail)
- [✉️ Email Example](#️-email-example)
- [🧪 How to Run](#-how-to-run)
- [🔐 Security Note](#-security-note)
- [📌 Future Enhancements](#-future-enhancements)
- [👤 Author](#-author)

---

## 📦 Project Overview

This system allows vehicle owners to:

- Register themselves and their vehicles
- Schedule and manage inspection appointments
- Select inspectors based on compatibility (light, heavy, or motorcycle)
- Automatically send confirmation emails upon appointment creation
- View an audit trail of all email communications

Built using:

- ✅ **.NET 8**
- ✅ **C#**
- ✅ **SMTP** email integration (Gmail, Outlook, etc.)

---

## 🧠 Features

| Feature                                 | Description                                                                 |
|----------------------------------------|-----------------------------------------------------------------------------|
| 🚘 Vehicle Management                  | Register and link vehicles to customers                                     |
| 👥 Customer Management                | Register customers with contact information                                 |
| 🛠️ Inspector Management             | Register inspectors with specialization (Light, Heavy, Motorcycle)          |
| 📅 Appointment Scheduler              | Book, cancel, and complete appointments                                     |
| 📧 Email Notifications                | Send real-time confirmation emails to customers                             |
| 🗂️ Appointment History               | Filter appointments by customer, vehicle, or inspector                      |
| 📜 Email Log                          | Track success/failure of email deliveries                                   |

---

## 🧱 Architecture

PruebaC-sharp_IsaiAriza
│
├── Dependencies
│
├── Databases
│ └── Database.cs
│
├── Interfaces
│ ├── IAppointmentRepository.cs
│ ├── ICustomerRepository.cs
│ ├── IInspectorRepository.cs
│ ├── IPerson.cs
│ └── IVehicleRepository.cs
│
├── Models
│ ├── Appointment.cs
│ ├── Customer.cs
│ ├── Inspector.cs
│ ├── Person.cs
│ └── Vehicle.cs
│
├── Repositories
│ ├── AppointmentRepository.cs
│ ├── CustomerRepository.cs
│ ├── InspectorRepository.cs
│ └── VehicleRepository.cs
│
├── Services
│ ├── AppointmentService.cs
│ ├── CustomerService.cs
│ ├── InspectorService.cs
│ ├── PersonService.cs
│ ├── ValidationService.cs
│ └── VehicleService.cs
│
├── Utils
│ ├── AppointmentMenu.cs
│ ├── CustomerMenu.cs
│ ├── InspectorMenu.cs
│ ├── MainMenu.cs
│ ├── Validator.cs
│ └── VehicleMenu.cs
│
└── Program.cs


---

## 🚀 Getting Started

### 🔧 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Visual Studio or Visual Studio Code
- An SMTP-compatible email account (Gmail, Outlook, Hotmail, etc.)

### 📥 Clone the Repository

```bash
git clone https://github.com/Conusion103/PruebaC-sharp_NombreApellido.git
cd PruebaC-sharp_NombreApellido
📤 Email Configuration
The EmailSender class (located in Services/EmailSender.cs) is responsible for sending real emails using SMTP.

🛠 Configuration Fields
csharp
Copiar código
string smtpHost = "smtp.gmail.com"; // or "smtp.office365.com"
int smtpPort = 587;
bool enableSsl = true;

string fromEmail = "your-email@gmail.com";
string fromPassword = "your-app-password";
Gmail
Enable 2-Step Verification

Go to App Passwords

Generate a password for "Mail" > "Windows Computer"

Replace your credentials in EmailSender.cs

Outlook / Hotmail
Enable Two-Factor Authentication

Visit Microsoft App Passwords

Create an app password

Use the password in EmailSender.cs along with:

csharp
Copiar código
string smtpHost = "smtp.office365.com";
✉️ Email Example
An email sent after appointment scheduling:

yaml
Copiar código
Subject: Appointment Confirmation - Tecnomechanical Inspection

Dear [Customer Name],

Your appointment has been successfully scheduled.

🗓️ Date and Time: 2025-10-22 10:00 AM  
🚗 Vehicle: ABC123 - Toyota Corolla (2020)  
👷 Inspector: Juan Pérez (Light)

Thank you for trusting our service!

— Tecnomechanical Team
🧪 How to Run
1. Set Your Credentials
Edit EmailSender.cs in the Services/ folder to set up your email account and password.

2. Launch the App
bash
Copiar código
dotnet run
You’ll be greeted with the appointment management menu.

🔐 Security Note
DO NOT commit your real email credentials to GitHub.

To securely store credentials:

Use appsettings.json or environment variables

Or use dotnet user-secrets

Example:

bash
Copiar código
dotnet user-secrets set "Email:Username" "your-email@gmail.com"
dotnet user-secrets set "Email:Password" "your-app-password"
📌 Future Enhancements
🧩 Migrate from in-memory to persistent DB using Entity Framework Core

🌐 Build an ASP.NET Core MVC or Blazor front-end

🧾 Generate PDF confirmations

📎 Add email attachments

🔔 SMS notifications using Twilio

👤 Author
Isai Ariza
Clan: Caimán
GitHub: Conusion103

Educational project for backend logic, appointment systems, and email integration in .NET.
