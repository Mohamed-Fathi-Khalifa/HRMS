🏢 HRMS (Human Resource Management System)

A comprehensive Human Resource Management System (HRMS) designed using ASP.NET MVC architecture.
This system streamlines HR operations, enhances collaboration, and improves the overall employee experience.

🚀 Project Overview

The HRMS project provides tools for managing employees, tracking attendance, processing payroll, and evaluating performance — all within a structured and scalable .NET MVC application.

🧩 Architecture

The project follows a 3-layered architecture to ensure separation of concerns, scalability, and maintainability.

HRMS
├── HRMS.Entities → Contains entity models and data transfer objects (DTOs)
├── HRMS.DataAccess → Handles database operations and repositories (EF Core / LINQ)
├── HRMS.Utilities → Includes helper classes, constants, and shared utilities
└── HRMS.Web → MVC web layer (Controllers, Views, ViewModels)

💡 Key Features

👨‍💼 Employee Management – Create, update, and manage employee records.

🕒 Attendance Tracking – Monitor employee attendance and working hours.

💰 Payroll Management – Automate salary calculations and deductions.

📊 Performance Evaluation – Assess and review employee performance.

🔐 Authentication & Authorization – Secure access with role-based permissions.

📁 Layered Architecture – Clean separation between data, business, and presentation layers.

🛠️ Technologies Used

.NET 9 / ASP.NET MVC

Entity Framework Core

SQL Server

C#

Bootstrap / CSS / JavaScript

⚙️ Setup Instructions

Clone the repository:

git clone https://github.com/Mohamed-Fathi-Khalifa/HRMS.git

Open the solution in Visual Studio 2022 or later.

Set HRMS.Web as the Startup Project.

Update the connection string in appsettings.json under HRMS.Web.

Run the following commands in the Package Manager Console:

Update-Database

Start the project (Ctrl + F5).

📈 Future Enhancements

Integration with external payroll systems.

Advanced analytics dashboard for HR insights.

Email notifications and approval workflows.

Employee self-service portal.
