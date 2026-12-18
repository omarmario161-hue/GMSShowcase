
# Gym Management System (GMS)

A full-stack Gym Management System built with **ASP.NET Core MVC**, designed to streamline gym operations through structured business logic, data management, and an organized administrative interface.

This project demonstrates practical implementation of layered architecture, maintainable backend development, and common enterprise application patterns in the .NET ecosystem.

## Overview

GMS provides an administrative platform for managing essential gym operations, including members, training sessions, bookings, and attendance.

The application follows a multi-layered architecture to maintain separation of concerns and keep business logic independent from presentation and data-access responsibilities.

Login Credentials {
SuperAdmin : omar.hain@gmail.com P@ssw0rd
Admin : Ahmed.Mostafa@gmail.com P@ssw0rd
}

## Core Features

- **Dashboard:** Centralized overview of gym operations.
- **Member Management:** Manage gym member records.
- **Session Management:** Organize and manage training sessions.
- **Booking Management:** Create and manage member bookings.
- **Attendance Tracking:** Record and monitor session attendance.
- **Data Validation:** Apply validation rules to incoming data.
- **Error Handling:** Consistent operation results and error handling.

## Architecture

The solution follows a layered architecture:

| Layer | Responsibility |
|---|---|
| MVC / Presentation Layer | User interface, controllers, and request handling |
| Business Logic Layer (BLL) | Business rules, services, and application operations |
| Data Access Layer (DAL) | Database operations and persistence |

This separation promotes maintainability, testability, and scalability.

## Technical Stack

- **Language:** C#
- **Framework:** ASP.NET Core MVC
- **ORM:** Entity Framework Core
- **Architecture:** Layered Architecture
- **Object Mapping:** AutoMapper
- **Validation:** FluentValidation and Custom Validation
- **Design Pattern:** Result Pattern
- **Database:** SQL Server

## Engineering Practices

- Separation of concerns
- Service-based business logic
- Centralized operation results using the Result Pattern
- Object-to-object mapping with AutoMapper
- Server-side validation
- Structured error handling
- Maintainable and reusable application components

## Project Structure

```text
GMSShowcase/
├── GymManagementSystem.MVC/
│   ├── Controllers/
│   ├── Views/
│   └── wwwroot/
├── GymManagementSystem.BLL/
│   └── Services/
├── GymManagementSystem.DAL/
│   └── Repositories/
└── GymManagementSystem.slnx
```

*The structure above represents the main architectural components; individual folders may vary.*

## Getting Started

### Prerequisites

- Visual Studio 2022 or later
- Compatible .NET SDK
- SQL Server

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/omarmario161-hue/GMSShowcase.git
   ```

2. Navigate to the project directory:

   ```bash
   cd GMSShowcase
   ```

3. Open the solution in Visual Studio.
4. Configure your database connection string.
5. Apply the required Entity Framework Core migrations, if necessary.
6. Set `GymManagementSystem.MVC` as the startup project.
7. Build and run the application.

## Purpose

This project was developed to demonstrate practical backend engineering skills using the .NET ecosystem, with an emphasis on clean architecture, business logic organization, data management, and maintainable application design.

---

**Developed by Omar Samir Hain**
