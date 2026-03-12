# Taxi Service Management System (Windows Application)

A comprehensive management solution for taxi services developed in **2018**. This application is designed to streamline the administration of drivers, vehicles, and passengers, providing an efficient way to manage urban transportation workflows.

## 📋 Overview
The system allows for full registration and management of the core components of a taxi agency. It provides tools for tracking transport assets and searching through defined routes to optimize service delivery. Built with a modular approach, this project is highly extensible for future enhancements.

## ✨ Key Features
- **Fleet Management:** Register and manage vehicle information.
- **Personnel Tracking:** Complete profiles for drivers.
- **Passenger Database:** Maintain records for regular customers.
- **Route Navigation:** Search and manage service routes.
- **Extensibility:** The architecture allows developers to easily add new modules or features.

## 🛠 Technical Stack
- **Platform:** Windows Forms (WinForms)
- **Language:** C# / .NET
- **Database:** SQL Server

## 🚀 Database Setup & Installation

To run this project, you need to attach the provided database file to your SQL Server instance:

1. **Attach Database:**
   - Locate the `.mdf` file inside the project directory.
   - Open **SQL Server Management Studio (SSMS)**.
   - Right-click on **Databases** and select **Attach...**.
   - Click **Add**, select the `.mdf` file, and confirm.
   
2. **Configuration:**
   - Open the project in Visual Studio.
   - Update the connection string in the `App.config` file to point to your local SQL Server instance.

3. **Run:**
   - Build the solution and press `F5` to start the application.

---
*Developed in 2018 | Designed for stability and growth.*