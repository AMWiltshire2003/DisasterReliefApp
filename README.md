# Disaster Relief App

## Overview
The **Disaster Relief App** is a web application designed to streamline disaster response efforts. It allows users to register and log in, report incidents, donate resources, and manage volunteer efforts. Built with **ASP.NET Core MVC** and **Entity Framework Core**, it ensures secure data handling and efficient workflow for disaster relief coordination.

**Real-world example:** During natural disasters like floods or fires, this app helps track incidents, manage donations, and coordinate volunteers.

---

## Features

### 1. User Authentication
- **Register:** Users can create accounts with name, email, password, and role.
- **Login:** Users can log in securely with hashed passwords.
- **Role-based access:** Supports roles such as admin and regular user.

### 2. Incident Reporting
- **Create incidents:** Submit disaster reports including title, description, location, and status.
- **View incidents:** Browse and inspect details of submitted incidents.
- **Edit/Delete incidents:** Authorized users can update or remove incidents.
- **Validation:** Ensures required fields are filled and data is valid.

### 3. Donation Management
- **Create donations:** Record donations including donor name, item type, quantity, and notes.
- **View donations:** Track and manage donated resources.
- **Edit/Delete donations:** Authorized users can modify or remove entries.
- **Validation:** Prevents missing or invalid donation information.

### 4. Volunteer Management
- **Add volunteers:** Register volunteers with necessary contact information.
- **View volunteers:** Track registered volunteers.
- **Prevent duplicates:** Ensures the same volunteer isn’t added multiple times.

---

## Technical Details

- **Architecture:** MVC (Model-View-Controller)
- **Backend:** C# with ASP.NET Core
- **Database:** Entity Framework Core (SQL Server or In-Memory for testing)
- **Authentication:** Cookie-based authentication with password hashing
- **Testing:** Unit testing with xUnit; integration testing with In-Memory database
- **Load & Stress Testing:** Simulated high traffic using Apache JMeter
- **Validation:** Data annotations ensure required fields and proper formats

---

## Project Structure

DisasterReliefApp/
├── Controllers/ # Handles HTTP requests and app logic
│ ├── AccountController.cs
│ ├── IncidentsController.cs
│ └── DonationsController.cs
├── Data/ # Database context
│ └── AppDbContext.cs
├── Models/ # Data models
│ ├── User.cs
│ ├── IncidentReport.cs
│ └── Donation.cs
├── Views/ # Razor pages
├── wwwroot/ # Static files (CSS, JS, images)
├── Program.cs # Entry point
└── Tests/ # Unit and integration tests


---

## Running the Project

Access the app at https://localhost:7104/.

## Testing

Unit Tests: Validate backend logic, data access, and API endpoints using xUnit.

Integration Tests: Test end-to-end interactions with in-memory database.

Load & Stress Tests: Simulate multiple users using Apache JMeter to measure app performance.

Real-World Use Cases
Coordinating donations during natural disasters.

Tracking incidents for government or NGO disaster response.

Managing volunteers for emergency relief operations.

## Notes

Passwords are hashed before storage.

Data validation is enforced using data annotations.

The app supports role-based access control.

## Author
Adrian Wiltshire 

---
