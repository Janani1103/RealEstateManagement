# 🏠 Real Estate Management System

A **Windows Forms desktop application** built with **C# and .NET**, designed to streamline real estate operations. It provides a centralized platform to manage properties, owners, clients, and sales transactions, along with a built-in reporting module.

---

## 📋 Table of Contents

- [About the Project](#about-the-project)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Database Schema](#database-schema)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Screenshots](#screenshots)

---

## 📖 About the Project

The **Real Estate Management System** is a desktop application developed to help real estate agencies manage their day-to-day operations efficiently. It covers the full lifecycle — from registering property owners and listing properties, to managing client inquiries and recording property sales — all backed by a **SQL Server** database.

---

## ✨ Features

### 🏡 Property Management
- Add new properties with details: **Type**, **Size**, **Price**, and **Address**
- Link properties to their respective owners
- Update or delete property records directly from the data grid
- Search properties by owner

### 👤 Owner Management
- Register and manage property owners with: **Name**, **Phone**, **Email**, and **Address**
- View all properties associated with a selected owner
- Edit owner records inline with save functionality

### 👥 Client Management
- Add and manage client profiles: **Name**, **Phone**, **Email**, and **Address**
- View all registered clients in an interactive data grid
- Inline editing and deletion support

### 💰 Sales Management
- Record property sales by linking **Client**, **Property**, **Selling Price**, and **Date**
- Search and select Clients and Properties from dedicated search pop-ups
- Maintain a complete sales history with editable records

### 📊 Reports
- Generate **Sales Reports** using RDLC report templates
- View **Sales by Property** with price and date breakdown
- View **Sales by Property Type** for type-wise analysis
- Built-in **Report Viewer** control for viewing and printing reports

---

## 🛠 Tech Stack

| Technology         | Details                          |
|--------------------|----------------------------------|
| **Language**       | C# (.NET Framework)              |
| **UI Framework**   | Windows Forms (WinForms)         |
| **Database**       | Microsoft SQL Server Express     |
| **Reporting**      | Microsoft RDLC Report Viewer     |
| **ORM/Data**       | ADO.NET (`SqlConnection`, `SqlDataAdapter`, `DataTable`) |
| **IDE**            | Visual Studio                    |

---

## 🗄 Database Schema

The application connects to a SQL Server database called **`RealEstateDB`** with the following tables:

### `Owner`
| Column    | Type         | Description              |
|-----------|--------------|--------------------------|
| `Id`      | VARCHAR(10)  | Primary Key              |
| `Name`    | VARCHAR(100) | Owner's full name        |
| `Phone`   | VARCHAR(20)  | Contact phone number     |
| `Email`   | VARCHAR(100) | Email address            |
| `Address` | TEXT         | Residential address      |

### `Property`
| Column    | Type         | Description              |
|-----------|--------------|--------------------------|
| `Id`      | VARCHAR(10)  | Primary Key              |
| `Type`    | VARCHAR(50)  | Property type (e.g., House, Apartment) |
| `Size`    | DECIMAL      | Size (sq. ft or m²)     |
| `Owner`   | VARCHAR(10)  | Foreign Key → `Owner.Id` |
| `Price`   | DECIMAL      | Listed price             |
| `Address` | TEXT         | Property address         |

### `Client`
| Column    | Type         | Description              |
|-----------|--------------|--------------------------|
| `Id`      | VARCHAR(10)  | Primary Key              |
| `Name`    | VARCHAR(100) | Client's full name       |
| `Phone`   | VARCHAR(20)  | Contact phone number     |
| `Email`   | VARCHAR(100) | Email address            |
| `Address` | TEXT         | Client address           |

### `Sale`
| Column       | Type         | Description                  |
|--------------|--------------|------------------------------|
| `Id`         | VARCHAR(10)  | Primary Key                  |
| `ClientId`   | VARCHAR(10)  | Foreign Key → `Client.Id`    |
| `PropertyId` | VARCHAR(10)  | Foreign Key → `Property.Id`  |
| `Price`      | DECIMAL      | Final selling price          |
| `Date`       | DATETIME     | Date of sale                 |

---

## 📁 Project Structure

```
RealEstateManagement/
│
├── RealEstateManagement.sln          # Visual Studio Solution file
│
└── RealEstateManagement/
    ├── Program.cs                    # Application entry point
    ├── Form1.cs / Form1.Designer.cs  # Home Page (main navigation hub)
    │
    ├── PropertyForm.cs               # Property management form
    ├── OwnerForm.cs                  # Owner management form
    ├── ClientForm.cs                 # Client management form
    ├── SalesForm.cs                  # Sales transaction form
    ├── ReportForm.cs                 # Report viewer form
    │
    ├── SearchOwnerForm.cs            # Popup to search and select owners
    ├── SearchClientForm.cs           # Popup to search and select clients
    ├── SearchPropertyForm.cs         # Popup to search and select properties
    │
    ├── SalesReport.rdlc              # Sales report definition (RDLC)
    │
    ├── RealEstateDBDataSet.xsd       # DataSet schema (Sale table)
    └── RealEstateDBDataSet1.xsd      # DataSet schema (extended)
```

---

## ✅ Prerequisites

Before running this application, ensure you have the following installed:

- [Visual Studio 2019/2022](https://visualstudio.microsoft.com/) (with .NET desktop development workload)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [SQL Server Management Studio (SSMS)](https://aka.ms/ssmsfullsetup) *(optional but recommended)*
- Microsoft Report Viewer (RDLC) runtime

---

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Janani1103/RealEstateManagement.git
cd RealEstateManagement
```

### 2. Set Up the Database

Open **SQL Server Management Studio** and run the following SQL script to create the database and tables:

```sql
CREATE DATABASE RealEstateDB;
GO

USE RealEstateDB;
GO

CREATE TABLE Owner (
    Id      VARCHAR(10)  PRIMARY KEY,
    Name    VARCHAR(100) NOT NULL,
    Phone   VARCHAR(20),
    Email   VARCHAR(100),
    Address TEXT
);

CREATE TABLE Property (
    Id      VARCHAR(10)  PRIMARY KEY,
    Type    VARCHAR(50),
    Size    DECIMAL(10, 2),
    Owner   VARCHAR(10)  REFERENCES Owner(Id),
    Price   DECIMAL(15, 2),
    Address TEXT
);

CREATE TABLE Client (
    Id      VARCHAR(10)  PRIMARY KEY,
    Name    VARCHAR(100) NOT NULL,
    Phone   VARCHAR(20),
    Email   VARCHAR(100),
    Address TEXT
);

CREATE TABLE Sale (
    Id         VARCHAR(10)  PRIMARY KEY,
    ClientId   VARCHAR(10)  REFERENCES Client(Id),
    PropertyId VARCHAR(10)  REFERENCES Property(Id),
    Price      DECIMAL(15, 2),
    Date       DATETIME
);
```

### 3. Configure the Connection String

The application uses SQL Server Express with **Windows Authentication**. The default connection string in each form is:

```
Data Source=.\SQLEXPRESS; Initial Catalog=RealEstateDB; Integrated Security=True
```

> ⚠️ **Note:** If your SQL Server instance name is different, update the `connectionString` variable in each form file (`ClientForm.cs`, `OwnerForm.cs`, `PropertyForm.cs`, `SalesForm.cs`, `ReportForm.cs`).

### 4. Update the Report Path

In `ReportForm.cs`, update the RDLC report path to match your local machine:

```csharp
reportViewer1.LocalReport.ReportPath = @"YOUR_LOCAL_PATH\RealEstateManagement\SalesReport.rdlc";
```

### 5. Build and Run

1. Open `RealEstateManagement.sln` in **Visual Studio**
2. Restore NuGet packages if prompted
3. Press **F5** or click **Start** to build and run the application

---

## 💡 Usage

| Module         | How to Access                            | Actions Available                          |
|----------------|------------------------------------------|--------------------------------------------|
| **Home Page**  | Launches on startup                      | Navigate to all modules                    |
| **Properties** | Click "Property" on Home Page            | Add, Edit, Delete, Save, Search by Owner   |
| **Owners**     | Click "Owner" on Home Page               | Add, Edit, Delete, Save, View Properties   |
| **Clients**    | Click "Client" on Home Page              | Add, Edit, Delete, Save                    |
| **Sales**      | Click "Sale" on Home Page                | Record a sale, Search client/property      |
| **Reports**    | Click "Report" on Home Page              | View RDLC sales reports, Print             |

---

## 📸 Screenshots

> *(Add screenshots of each form here once the application is running)*

| Home Page | Property Form |
|-----------|---------------|
| *(screenshot)* | *(screenshot)* |

| Owner Form | Sales Form |
|------------|------------|
| *(screenshot)* | *(screenshot)* |

| Client Form | Report Viewer |
|-------------|---------------|
| *(screenshot)* | *(screenshot)* |

---

## 🤝 Contributing

Contributions are welcome! Please fork the repository and submit a pull request.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

## 👩‍💻 Author

**Janani Nethma**  
📧 [jananinethma570@gmail.com]  
🐙 [GitHub Profile](https://github.com/Janani1103)

---

> Built with ❤️ using C# Windows Forms and SQL Server
#   R e a l E s t a t e M a n a g e m e n t  
 