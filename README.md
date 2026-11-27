# Sheba Pharmacy Management System (PMS2025)

**PMS2025** is a C# Windows Forms (`.NET Framework v4.7.2`) desktop application for **Sheba Pharmacy**, using `SqlClient` to connect to a Microsoft SQL Server database (`PMS2025`). Based on the uploaded files, it includes an **Admin** portal with a **Home** sales dashboard and an **Employee Management** module, while referencing additional screens and controls such as `login`, `MedicinesControl`, and `MyProfileControl`.

## Features Included in Uploaded Code

* **Admin Portal (`Admin`):** Switches views inside a right-hand panel (`pnlRight`) for Home, Employees, Medicines, and My Profile, and supports logging out back to the login form or exiting the application when closed.
* **Dashboard & Sales Analytics (`HomeControl`):** Displays **Sheba Pharmacy DashBoard**, plots column charts for **TotalSale Vs Date** (last 5 days from `Sales`) and **Medicine Vs Sell-Quantity** (grouped by `SoldMedi`), shows today's total sale in Taka and the highest-selling medicine, and toggles a **Sales Details** data grid (`dgbDetails`) querying `Sales_Id`, `SalesDate`, `SalesQuantity`, `SalesPrice`, and `SoldMedi`.
* **Employee Management (`EmployeeControl`):** Lists non-admin users (`Role != 'Admin'`) from the `LogIn` table, auto-generates sequential IDs (`Emp-201`, `Emp-202`, ...), and supports adding, searching by ID or name, double-clicking a row to load fields, updating, deleting with confirmation, and clearing inputs.

## Key Files in Upload

* `Admin.cs`, `Admin.Designer.cs`, `Admin.resx` – Main administrator window, sidebar navigation, and panel container.
* `HomeControl.cs`, `HomeControl.Designer.cs` – Dashboard charts, daily sales and top-medicine summaries, and toggleable sales records grid.
* `EmployeeControl.cs`, `EmployeeControl.Designer.cs`, `EmployeeControl.resx` – CRUD and search interface for employee accounts in `LogIn`.
* `DataAccess.cs` – Wraps `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, and `DataSet` for query and DML execution.
* `App.config` – Configures `.NET Framework,Version=v4.7.2` startup settings.

