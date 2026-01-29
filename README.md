# Museum management app

Desktop application for managing museum visit records, built in C# Windows Forms with a multi-layer client–server architecture.
Project is developed as part of the Software Design course, using Larman’s software development methodology and covering five stages: requirements definition, analysis, design, implementation, and testing.

**Features:**
- Manage museum visit records: add, view, update, and delete entries.
- Visitor management
- Exhibit management
- Curator login/logout
- Track visit records with ratings, additional materials, and timing

## Project Structure
```
MuseumProject/
├── ApplicationLogic/     # Business logic and system operations
├── Common/               # Data Transfer Objects
├── DatabaseBroker/       # Database access layer
├── Domain/               # Business entities and concepts
├── Server/               # Server application
├── Storage/              # Repository implementation
├── SystemOperations/     # Atomic business operations
└── View/                 # Windows Forms UI
```

## Getting started

**Technologies:**
- C# (.NET 8) – for application logic
- Windows Forms – for desktop GUI
- SQL Server / SSMS – for database management
- Visual Studio – IDE for building and running the project

**Steps:**
1. Install **Visual Studio** with **.NET desktop development** workload.  
2. Install **SQL Server** and **SQL Server Management Studio (SSMS)**.  
3. Clone this repo
4. Open the solution file (.sln) in Visual Studio.
5. Update the connection string in the server project to match your SQL Server instance, if needed.
6. Run the server (Server project) first and click Start to initialize it.
7. Run the client (View project) next and log in as a curator to access the system.

