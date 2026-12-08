<div align="center">

# 🏦 BANKING MANAGEMENT SYSTEM

### A Windows Desktop Banking Application Built with C# and .NET Framework

A structured banking management application with client administration, user access control, financial transactions, OTP verification, dashboard analytics, and automated unit testing.

<br/>

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-Desktop%20UI-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![xUnit](https://img.shields.io/badge/xUnit-Testing-5C2D91?style=for-the-badge)](https://xunit.net/)
[![Moq](https://img.shields.io/badge/Moq-Mocking-6B7280?style=for-the-badge)](https://github.com/devlooped/moq)

<br/>

**[Repository](https://github.com/Anouar-Derja/PrBank-Management-System)**
&nbsp;•&nbsp;
**[Developer Portfolio](https://anouarderja.com/)**

</div>

---

## 📌 Overview

The **Banking Management System** is a C# Windows Forms application designed to manage common banking administration workflows through a desktop interface.

The application brings together client records, user management, banking transactions, transaction history, dashboard summaries, and account-access controls. Its codebase is organized into separate presentation, business, and data-access projects, with a dedicated test project for validating business behavior.

The project focuses on practical software engineering concepts: object-oriented programming, separation of concerns, interface-based design, dependency injection, database access with ADO.NET, and unit testing with xUnit and Moq.

> This is a software development project for demonstrating application design and banking workflows. It is not a real banking service and should not be used to process real funds or sensitive customer data.

## ✨ Features

### 👥 Client Management
- Add new clients.
- View and browse client records.
- Search for a client.
- Update client information.
- Find and delete client records.

### 👤 User & Access Management
- User login and session handling.
- Add and manage application users.
- Update user information.
- Role- and permission-based access control.
- Restrict protected operations according to user permissions.

### 💳 Banking Operations
- Deposit funds.
- Withdraw funds.
- Transfer funds between accounts.
- View transaction history.
- Retrieve transactions associated with an account.
- Track account balances and transaction details.

### 📊 Dashboard
- Total clients.
- Total users.
- Total balance.
- Transaction summaries.
- Recent transaction information.

### 🔐 Verification & Account Security
- OTP verification workflow.
- Password reset functionality.
- Reset-token validation.
- Permission checks for protected actions.
- Current-user session management.

### 🎨 Desktop User Interface
- Windows Forms desktop application.
- Dark navy interface with electric-blue and cyan accents.
- Reusable styling for forms and controls.
- Dashboard cards, navigation, and transaction views.
- DataGridView styling for readable client and transaction data.

## 🏗️ Architecture

The solution uses a **three-layer architecture** to separate user interface concerns, business rules, and database operations. A separate test project verifies selected business-layer behavior.

```mermaid
flowchart TB
    UI["Presentation Layer<br/>BANK WITH C#<br/>Windows Forms"]
    BL["Business Logic Layer<br/>BankingBusiness<br/>Rules • Validation • Permissions"]
    DAL["Data Access Layer<br/>BankingDataAccess<br/>ADO.NET • SQL Operations"]
    DB[("Microsoft SQL Server")]
    TEST["Banking.Tests<br/>xUnit • Moq"]

    UI --> BL
    BL --> DAL
    DAL --> DB
    TEST -. "tests business logic with mocked dependencies" .-> BL
```

### Solution Projects

| Project | Responsibility |
|---|---|
| `BANK WITH C#` | Windows Forms presentation layer and user interaction |
| `BankingBusiness` | Business operations, validation, permissions, and data abstractions |
| `BankingDataAccess` | SQL Server communication and ADO.NET data operations |
| `Banking.Tests` | Unit tests for business behavior using xUnit and Moq |

### Layer Responsibilities

**1. Presentation Layer**
- Displays forms and application screens.
- Collects user input.
- Presents operation results and validation feedback.
- Calls business-layer operations.

**2. Business Logic Layer**
- Coordinates client, user, dashboard, and transaction operations.
- Applies application rules and validation.
- Handles permission checks.
- Defines interfaces that abstract data-access operations.

**3. Data Access Layer**
- Communicates with SQL Server.
- Executes database queries and commands using ADO.NET.
- Maps database results to application data.

**4. Testing Project**
- Tests business behavior independently of the live database.
- Uses mocks to replace data-access dependencies.
- Organizes tests by functional area.

## 🧠 Engineering Concepts

The project demonstrates the following concepts in its implementation:

| Concept | How it is used |
|---|---|
| Object-Oriented Programming | Organizes application behavior into classes and objects |
| Three-Layer Architecture | Separates presentation, business logic, and data access |
| Separation of Concerns | Keeps UI, business rules, and database operations distinct |
| Dependency Injection | Supplies replaceable dependencies to business classes |
| Interface-Based Design | Abstracts data operations behind interfaces |
| Adapter Pattern | Connects business-facing data abstractions to data-access implementations |
| Unit Testing | Verifies business behavior independently |
| Mocking | Replaces database-facing dependencies during unit tests |
| Arrange–Act–Assert | Structures test setup, execution, and assertions |
| Role / Permission Checks | Controls access to protected application operations |
| ADO.NET | Executes SQL Server database operations |

## 🧪 Unit Testing

The solution includes a dedicated **`Banking.Tests`** project using:

- **xUnit** — test framework.
- **Moq** — mock objects for isolating business logic.
- **Arrange–Act–Assert (AAA)** — a clear structure for test cases.

### Test Areas

| Test area | Focus |
|---|---|
| `CurrentUserTests` | Current-user session behavior |
| `CustomerTests` | Customer business operations |
| `UserTests` | User management behavior |
| `PermissionTests` | Permission validation |
| `RequirePermissionTests` | Enforcement of permission requirements |
| `TransactionTests` | Banking transaction behavior |
| `TransactionTypeTests` | Transaction-type logic |
| `DashboardTests` | Dashboard data operations |

### Run the Tests

1. Open `BANK WITH C#.sln` in Visual Studio.
2. Allow NuGet packages to restore.
3. Build the solution.
4. Open **Test → Test Explorer**.
5. Select **Run All Tests**.

You can also run the test project from a Visual Studio Developer Command Prompt after restoring its dependencies:

```powershell
vstest.console.exe path\to\Banking.Tests.dll
```

## 🛠️ Technology Stack

| Technology | Role |
|---|---|
| C# | Main programming language |
| .NET Framework 4.8 | Application framework |
| Windows Forms | Desktop user interface |
| Microsoft SQL Server | Relational database |
| ADO.NET | Database connectivity and commands |
| xUnit | Unit testing |
| Moq | Dependency mocking |
| Visual Studio | Development environment |
| Git & GitHub | Version control and source hosting |

## ⚙️ Requirements

Before running the application, install:

- Windows.
- Visual Studio with **.NET desktop development** workload.
- .NET Framework 4.8 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recommended for database administration.

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Anouar-Derja/PrBank-Management-System.git
cd PrBank-Management-System
```

### 2. Open the Solution

Open the solution file:

```text
BANK WITH C#.sln
```

in Visual Studio.

### 3. Configure SQL Server

Configure the database connection settings used by the Data Access project for your local SQL Server instance.

Before running the application:

- Make sure SQL Server is running.
- Make sure the required database and tables exist.
- Verify the connection string points to your local database.
- Do not commit personal credentials or production connection strings.

### 4. Restore Dependencies

In Visual Studio, restore the solution's NuGet packages.

### 5. Build the Solution

Select:

**Build → Build Solution**

Resolve any missing package or configuration issues reported by Visual Studio.

### 6. Run the Application

Set the Windows Forms project (`BANK WITH C#`) as the startup project and press **F5**.

### 7. Run Unit Tests

Open Test Explorer and choose **Run All Tests**.

## 📁 Repository Structure

```text
PrBank-Management-System/
│
├── BANK WITH C#.sln
│
├── BANK WITH C#/
│   └── Windows Forms presentation project
│       ├── Forms
│       ├── Form designers and resources
│       └── Application assets
│
├── BankingBusiness/
│   ├── Business classes
│   ├── Data abstraction interfaces
│   ├── Data adapters
│   └── Permission and transaction logic
│
├── BankingDataAccess/
│   ├── SQL Server data-access classes
│   ├── ADO.NET operations
│   └── Database connection settings
│
├── Banking.Tests/
│   ├── CurrentUserTests/
│   ├── CustomerTests/
│   ├── DashboardTests/
│   ├── PermissionTests/
│   ├── TransactionTests/
│   └── UserTests/
│
├── Images/
│   └── Application screenshots and UI assets
│
└── README.md
```

## 🔒 Security & Responsible Use

This project demonstrates authentication, OTP verification, password-reset flows, and permission checks. These features should not be interpreted as a security certification.

For any real financial application, additional controls and independent security review would be necessary, including secure secret management, robust password hashing, rate limiting, audit trails, database transaction guarantees, encryption in transit and at rest, and operational monitoring.

Never use real customer information or real banking credentials in development or demonstration environments.

## 🗺️ Possible Next Improvements

Potential areas for future development include:

- Expand unit and integration test coverage.
- Add automated build and test workflows.
- Improve structured application logging.
- Review database transaction boundaries for all financial operations.
- Strengthen OTP rate limiting and verification lifecycle controls.
- Improve accessibility and high-DPI / responsive desktop layouts.
- Document database setup and test data more fully.

## 👨‍💻 Author

**Anouar Derja**  
Backend-Focused Software Developer

- **GitHub:** [Arun Kumar S R](https://github.com/arungowda2005)

- **Project Repository:** [Bank-Management-System](https://github.com/arungowda2005/Bank-Management-System.git)

---

<div align="center">

**Designed with care. Built with C#. Improved through testing.**

</div>
