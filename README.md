# PSMS – Pharmacy Storage Management System

## Overview

PSMS (Pharmacy Storage Management System) is a C# console-based application designed to simplify pharmacy inventory and supplier management.

The system provides essential tools for managing medicine information, monitoring stock levels, tracking expiration dates, handling supplier transactions, and recording sales operations.

The project was developed with a focus on applying Object-Oriented Programming (OOP) concepts in a practical management system.

## Features

### 1. Authentication & User Management
- User login and authentication.
- Add new users.
- Logout and exit functionality.

### 2. Medicine Management
- Add new medicines.
- Update existing medicine information.
- Remove medicines.
- Organize medicines by categories.
- Support for two medicine types:
  - Prescription Medicine.
  - Over-The-Counter (OTC) Medicine.
- Track medicine prices, expiration dates, and manufacturers.
- Optional age-check requirement for OTC medicines.

### 3. Inventory Management
- View available medicines and their quantities.
- Set minimum stock thresholds.
- Detect low-stock medicines.
- Identify expired medicines.
- Display stock alerts to help prevent shortages and expired medicine sales.

### 4. Supplier Management
- Add new suppliers.
- Update supplier information.
- Remove suppliers.
- Store supplier contact information, including phone numbers, emails, and addresses.
- View medicines associated with each supplier.

### 5. Transaction Management
- Record supplier transactions.
- Record customer sales transactions.
- Automatically update inventory quantities after purchases and sales.
- Prevent sales when the available stock is insufficient.
- View supplier transaction records and sales history.

### 6. Medicine Search
- Search for medicines by name.
- Display medicine details and current stock information.

## Object-Oriented Programming Concepts

The project demonstrates several fundamental OOP concepts:

- **Abstraction:** Using an abstract `Medicine` base class.
- **Inheritance:** Implementing `PrescriptionMedicine` and `OTCMedicine` as derived classes.
- **Polymorphism:** Overriding the `DisplayInfo()` method to provide type-specific information.
- **Encapsulation:** Using private fields and public getter/setter methods.
- **Constructors:** Using parameterized constructors to initialize objects.
- **Object Relationships:** Connecting medicines, suppliers, inventory records, and transactions.

## Technologies Used

- C#
- .NET
- Object-Oriented Programming (OOP)
- Generic Collections (`List<T>`)
- LINQ operations
- Console-based User Interface

## Data Storage

The current version uses in-memory collections (`List<T>`) to manage application data.

Data is maintained during the application's execution and is not permanently stored in a database.

## Project Structure

The main classes include:

| Class | Responsibility |
|---|---|
| `Medicine` | Base class for medicine information |
| `PrescriptionMedicine` | Represents prescription medicines |
| `OTCMedicine` | Represents over-the-counter medicines |
| `StockRecord` | Manages inventory quantities and thresholds |
| `Supplier` | Stores supplier information |
| `Record` | Represents a transaction record |
| `Supplier_Record` | Groups transactions by supplier |
| `Program` | Handles application flow and user interaction |

## Future Improvements

- Integrate a relational database for persistent data storage.
- Improve authentication and password security.
- Implement stronger input validation and error handling.
- Introduce a graphical user interface.
- Add advanced inventory reports and statistics.

## Project Type

Educational Team Project – C# Console Application

