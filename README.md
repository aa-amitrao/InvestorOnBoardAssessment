Investor Registration Module
Overview
This project is a working prototype of the Investor Registration Module developed as part of the Investor Onboarding Portal technical assessment.
The solution follows a layered architecture based on Domain-Driven Design (DDD) principles and demonstrates a complete CRUD implementation using ASP.NET Core 8 Web API, Angular 18, and SQL Server.
________________________________________
Technology Stack
Backend
•	ASP.NET Core 8 Web API
•	Entity Framework Core 8
•	SQL Server
•	Serilog
•	Swagger / OpenAPI
Frontend
•	Angular 18
•	Bootstrap 5
•	Reactive Forms
•	Angular Router
•	HttpClient
Database
•	Microsoft SQL Server
________________________________________
Architecture
The backend follows a layered DDD architecture.
InvestorRegistration.API
        │
        ▼
InvestorRegistration.Application
        │
        ▼
InvestorRegistration.Domain
        │
        ▼
InvestorRegistration.Infrastructure
        │
        ▼
SQL Server
________________________________________
Features
•	Investor Registration
•	Investor Dashboard
•	View All Investors
•	Edit Investor Details
•	Delete Investor
•	Client-side Validation
•	REST API
•	Swagger Documentation
•	Serilog Logging
•	SQL Server Integration
________________________________________
Project Structure
InvestorRegistrationAssessment

│
├── Backend
│   └── InvestorRegistration
│
├── Frontend
│   └── InvestorRegistrationUI
│
├── Database
│   └── InvestorRegistration.sql
│
├── Screenshots
│
└── README.md
________________________________________
Prerequisites
Install the following software before running the application.
•	Visual Studio 2022
•	.NET 8 SDK
•	SQL Server 2019 or later
•	SQL Server Management Studio (SSMS)
•	Node.js 20.x LTS
•	Angular CLI 18
________________________________________
Database Setup
1.	Open SQL Server Management Studio (SSMS).
2.	Execute the SQL script located in:
Database/Investors.sql
This will create the required database objects.
________________________________________
Backend Setup
Step 1
Open the solution:
InvestorRegistration/InvestorRegistration.sln
________________________________________
Step 2
Restore NuGet packages.
Visual Studio restores packages automatically.
Or execute:
dotnet restore
________________________________________
Step 3
Update the SQL Server connection string in:
InvestorRegistration.API/appsettings.json
Example:
"ConnectionStrings": {
  "DefaultConnection":"Server=Your server name;Database=DB name;User Id=user_id;Password=*******;TrustServerCertificate=True;"
}
________________________________________
Step 4
Build the solution.
dotnet build
or use Build → Build Solution in Visual Studio.
________________________________________
Step 5
Run the API.
Swagger will be available at:
https://localhost:7149/swagger
________________________________________
Frontend Setup
Open a terminal.
Navigate to:
Frontend/InvestorRegistrationUI
Install packages:
npm install
Run the Angular application:
ng serve

Open:
http://localhost:4200
________________________________________
Logging
The application uses Serilog for logging.
Log files are generated automatically in:
Logs/
Example: Logs/log-2026-07-14.txt
________________________________________
API Documentation
Swagger UI:
https://localhost:7149/swagger
________________________________________
Application Workflow
1.	Execute the database script.
2.	Update the database connection string.
3.	Run the .NET API.
4.	Verify the API using Swagger.
5.	Run the Angular application.
6.	Open the Dashboard.
7.	Register a new investor.
8.	View, edit, or delete investor records.
________________________________________

Troubleshooting
Missing NuGet Packages
Run: 
dotnet restore
________________________________________
Missing Node Modules
Run:
npm install
________________________________________
CORS Error
•	Ensure the API is running before starting Angular.
•	Verify the Angular URL is allowed in the CORS configuration.
________________________________________
Database Connection Error
Verify the SQL Server connection string in:
InvestorRegistration.API/appsettings.json
________________________________________
Future Enhancements
•	JWT Authentication
•	Role-Based Authorization
•	Investor Profile Management
•	KYC Document Upload
•	Status Tracking
•	Admin Approval Workflow
•	Unit Testing
•	Docker Support
•	CI/CD Pipeline Integration
