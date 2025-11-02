🏥 Hospital Management System – ASP.NET Core MVC

A comprehensive Hospital Management System built with ASP.NET Core MVC, designed to manage patients, doctors, appointments, and medical records efficiently.
This project demonstrates role-based access, CRUD operations, and structured data management for a hospital or healthcare facility.

----------------------------------------

🏗️ Overview

The Hospital Management System is designed to streamline healthcare operations, providing:

Patient registration and management

Doctor and staff management

Appointment scheduling

Medical records and treatment history

Role-based access control for admin, staff, and doctors

The application is built using ASP.NET Core MVC, Entity Framework Core, and SQL Server for database management.

----------------------------------

🚀 Features
🧑‍⚕️ Patient Management

Add, update, and delete patient records

Track patient history, appointments, and treatments

🩺 Doctor & Staff Management

Manage doctor profiles and specialties

Assign staff roles and access permissions

📅 Appointment Scheduling

Schedule, update, and cancel appointments

View doctor availability

Send notifications (optional)

📝 Medical Records

Maintain detailed medical records

Store diagnosis, treatment, and prescriptions

🔒 Role-Based Access Control

Admin: Full access to all modules

Doctor: Access to assigned patient records and appointments

Staff: Limited access for administrative tasks

🖥️ User Interface

Clean, responsive MVC views

Bootstrap-powered for mobile-friendly UI

Structured navigation and dashboards

-----------------------------

🧱 Technologies Used
| Category         | Technology                                             |
| ---------------- | ------------------------------------------------------ |
| **Language**     | C#                                                     |
| **Framework**    | ASP.NET Core MVC (.NET 6/8)                            |
| **ORM**          | Entity Framework Core                                  |
| **Database**     | SQL Server                                             |
| **UI Framework** | Bootstrap 5, Razor Views                               |
| **Optional**     | Identity for authentication, SignalR for notifications |

---------------------------------

🧠 How It Works

Database: Uses EF Core Code-First approach to create tables for patients, doctors, appointments, and records.

Controllers: Handle CRUD operations and business logic for each module.

Views: Razor views render data in responsive tables and forms.

Role-Based Access: Authentication with Identity (optional) restricts access to modules.

Optional Features: Notifications, reporting dashboards, and charts for hospital metrics.

-------------------------------------------

🔮 Future Enhancements

Add payment and billing system for patients

Implement reporting and analytics dashboards

Integrate email/SMS notifications for appointments

Add role-based dashboards for admin, doctors, and staff

Implement real-time tracking of hospital beds or occupancy
