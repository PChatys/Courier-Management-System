# 📦 Courier Management System

A web-based system for managing courier company operations, built with **ASP.NET Core Razor Pages (C#)** and a relational **Microsoft SQL Server** database.

> **About the project:** This is my **second database-driven application developed during my engineering studies** in C#, created to practice web application architecture and relational database management (CRUD operations, table relationships, multi-table `INNER JOIN` queries, filtering, sorting, and query parameterization to prevent SQL Injection).

---

## 🚀 System Features

The application is divided into four core management modules:

1. **👥 Clients (`Pages/Clients`)**
   - Browse the list of clients along with the total number of sent parcels and search functionality
   - Add, edit, and delete client records (address and contact details)
   - View the shipment history associated with a selected client
2. **🚚 Couriers (`Pages/Delivery`)**
   - Manage employed couriers (add, edit, delete, and search records)
   - View the count and details of **active orders** and **all orders** assigned to a specific courier
3. **📦 Parcels (`Pages/Box`)**
   - Register new parcels (sender, recipient, weight, dimensions, price, and delivery address)
   - Quickly update parcel status directly from the table (*Delivery*, *Out for Delivery*, *Delivered*) with automatic delivery date assignment
   - Edit, delete, and search parcels
4. **📋 Orders (`Pages/Orders`)**
   - Assign registered parcels to specific couriers
   - Search and sort orders
   - Edit an order, revert its completion status, or delete it

---

## 🛠️ Tech Stack & Architecture

- **Language:** C#
- **Framework:** ASP.NET Core Razor Pages (.NET 8.0 / originally .NET 5.0)
- **Database:** Microsoft SQL Server (T-SQL)
- **Data Access:** ADO.NET (`System.Data.SqlClient` – direct handling of `SqlConnection`, `SqlCommand`, and `SqlDataReader`, with deterministic resource disposal via `using` blocks)
- **Security:** Parameterized queries (`SqlParameter`) mitigating SQL Injection vulnerabilities
- **Frontend:** HTML5, CSS3, Bootstrap, jQuery

---

## 📸 Application Screenshots

### Clients Module (`Pages/Clients`)
Client list, search bar, and preview of associated shipments:

<img alt="Clients Module" src="https://github.com/user-attachments/assets/f6a9a3cc-984b-4ace-a316-0b9cabc02ad1" />

### Couriers Module (`Pages/Delivery`)
Courier directory and overview of active and historical orders:

<img alt="Couriers Module" src="https://github.com/user-attachments/assets/0725489a-a082-4e1b-9c58-fe4846cdc616" />

### Parcels Module (`Pages/Box`)
Parcel registration and quick delivery status updates:

<img alt="Parcels Module" src="https://github.com/user-attachments/assets/7c3dc980-5bca-4f6e-91a9-e76518b292a3" />

### Orders Module (`Pages/Orders`)
Assigning parcels to couriers, sorting, and filtering:

<img alt="Orders Module" src="https://github.com/user-attachments/assets/37dcbe60-ebee-4b84-80f2-04dba9d97eae" />

---

## 🗄️ Database Structure

The database consists of **4 relational tables**: `Klienci` (Clients), `Kurierzy` (Couriers), `Przesylki` (Parcels), and `Zlecenia` (Orders).

### Entity-Relationship Diagram (ERD)
Relationships between the `Klienci`, `Przesylki`, `Zlecenia`, and `Kurierzy` tables:

<img alt="ERD Diagram" src="https://github.com/user-attachments/assets/b1a830a6-eada-4a0c-9fd5-b4e79decc845" />

### Tables & Columns Overview

#### 1. `Klienci` (Clients)
Stores information about parcel senders and recipients.

| Column | Data Type | Key / Constraints | Description |
| :--- | :--- | :--- | :--- |
| `ID_Klienta` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unique client identifier |
| `Imie` | `NVARCHAR(50)` | `NOT NULL` | Client's first name |
| `Nazwisko` | `NVARCHAR(50)` | `NOT NULL` | Client's last name |
| `Adres` | `NVARCHAR(100)` | `NOT NULL` | Street and building/apartment number |
| `Kod_Pocztowy` | `VARCHAR(10)` | `NOT NULL` | Postal code (e.g., `84-230`) |
| `Miasto` | `NVARCHAR(50)` | `NOT NULL` | City |
| `Telefon` | `VARCHAR(15)` | `NOT NULL` | Contact phone number |
| `Email` | `NVARCHAR(100)` | `NULL` | Client's email address |

#### 2. `Kurierzy` (Couriers)
Stores information about employed couriers handling deliveries.

| Column | Data Type | Key / Constraints | Description |
| :--- | :--- | :--- | :--- |
| `ID_Kuriera` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unique courier identifier |
| `Imie` | `NVARCHAR(50)` | `NOT NULL` | Courier's first name |
| `Nazwisko` | `NVARCHAR(50)` | `NOT NULL` | Courier's last name |
| `Telefon` | `VARCHAR(15)` | `NOT NULL` | Work phone number |
| `Email` | `NVARCHAR(100)` | `NULL` | Courier's email address |

#### 3. `Przesylki` (Parcels)
Stores detailed information about registered parcels and their delivery status.

| Column | Data Type | Key / Constraints | Description |
| :--- | :--- | :--- | :--- |
| `ID_Przesylki` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unique parcel tracking number |
| `ID_nadawcy` | `INT` | `FOREIGN KEY -> Klienci(ID_Klienta)` | Identifier of the sending client |
| `ID_Klienta` | `INT` | `FOREIGN KEY -> Klienci(ID_Klienta)` | Identifier of the receiving client |
| `Data_nadania` | `DATE` | `NOT NULL` | Date the parcel was sent |
| `Data_dostarczenia` | `DATE` | `NULL` | Delivery date (populated upon delivery) |
| `Status` | `NVARCHAR(50)` | `NOT NULL` | Parcel status (e.g., `Nadano`, `W doręczeniu`, `Dostarczono`) |
| `Waga` | `DECIMAL(10,2)` | `NOT NULL` | Parcel weight in kilograms |
| `Wymiary` | `VARCHAR(30)` | `NOT NULL` | Parcel dimensions (e.g., `30x45x50`) |
| `Adres_odbiorcy` | `NVARCHAR(100)` | `NOT NULL` | Destination delivery address |
| `Kod_pocztowy` | `VARCHAR(10)` | `NOT NULL` | Recipient's postal code |
| `Miasto_odbiorcy` | `NVARCHAR(50)` | `NOT NULL` | Destination city |
| `Cena` | `DECIMAL(10,2)` | `NOT NULL` | Shipping cost |

#### 4. `Zlecenia` (Orders)
Links registered parcels with the couriers assigned to deliver them.

| Column | Data Type | Key / Constraints | Description |
| :--- | :--- | :--- | :--- |
| `ID_Zlecenia` | `INT` | `PRIMARY KEY IDENTITY(1,1)` | Unique order identifier |
| `ID_Przesylki` | `INT` | `FOREIGN KEY -> Przesylki(ID_Przesylki)` | Assigned parcel |
| `ID_Kuriera` | `INT` | `FOREIGN KEY -> Kurierzy(ID_Kuriera)` | Courier fulfilling the order |

---

### Database Creation Script (T-SQL)

```sql
CREATE DATABASE FirmaKurierskaDB;
GO

USE FirmaKurierskaDB;
GO

CREATE TABLE Klienci (
    ID_Klienta INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(50) NOT NULL,
    Adres NVARCHAR(100) NOT NULL,
    Kod_Pocztowy VARCHAR(10) NOT NULL,
    Miasto NVARCHAR(50) NOT NULL,
    Telefon VARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Kurierzy (
    ID_Kuriera INT IDENTITY(1,1) PRIMARY KEY,
    Imie NVARCHAR(50) NOT NULL,
    Nazwisko NVARCHAR(50) NOT NULL,
    Telefon VARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Przesylki (
    ID_Przesylki INT IDENTITY(1,1) PRIMARY KEY,
    ID_nadawcy INT NOT NULL,
    ID_Klienta INT NOT NULL,
    Data_nadania DATE NOT NULL,
    Data_dostarczenia DATE NULL,
    Status NVARCHAR(50) NOT NULL,
    Waga DECIMAL(10, 2) NOT NULL,
    Wymiary VARCHAR(30) NOT NULL,
    Adres_odbiorcy NVARCHAR(100) NOT NULL,
    Kod_pocztowy VARCHAR(10) NOT NULL,
    Miasto_odbiorcy NVARCHAR(50) NOT NULL,
    Cena DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Przesylki_Nadawca FOREIGN KEY (ID_nadawcy) REFERENCES Klienci(ID_Klienta),
    CONSTRAINT FK_Przesylki_Odbiorca FOREIGN KEY (ID_Klienta) REFERENCES Klienci(ID_Klienta)
);

CREATE TABLE Zlecenia (
    ID_Zlecenia INT IDENTITY(1,1) PRIMARY KEY,
    ID_Przesylki INT NOT NULL,
    ID_Kuriera INT NOT NULL,
    CONSTRAINT FK_Zlecenia_Przesylki FOREIGN KEY (ID_Przesylki) REFERENCES Przesylki(ID_Przesylki),
    CONSTRAINT FK_Zlecenia_Kurierzy FOREIGN KEY (ID_Kuriera) REFERENCES Kurierzy(ID_Kuriera)
);
```

---

## 📈 Future Improvements

- Move the *Connection String* into `appsettings.json` and inject it via `IConfiguration`
- Extract database queries from `PageModel` classes into a dedicated data access layer (**Repository Pattern**)
- Implement asynchronous database operations (`async/await` – `OpenAsync()`, `ExecuteReaderAsync()`)
- Add user authentication and role-based authorization (Administrator, Courier)

---

## ⚙️ Running the Project Locally

1. Clone the repository:
   ```bash
   git clone [https://github.com/PChatys/Courier-Management-System.git](https://github.com/PChatys/Courier-Management-System.git)
   ```
2. Create the database in **SQL Server Management Studio (SSMS)** or **Visual Studio (SQL Server Object Explorer)** by executing the T-SQL script above.
3. Configure the *Connection String* for your local SQL Server instance in the project files (in the `Pages/` directory or `appsettings.json`).
4. Open `Aplikacja_Firmy_Kurierskiej.sln` in **Visual Studio 2022** and run the application using **IIS Express** (`F5`).
