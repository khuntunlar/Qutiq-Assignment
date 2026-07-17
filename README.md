# QHRM Product Management

QHRM Product Management is a simple ASP.NET Core MVC web application for managing products. It was built for the QHRM assignment using ASP.NET Core 10, Dapper, SQL Server 2022, Bootstrap 5, and a clean controller/service/repository structure.

## Project Overview

The application supports full product CRUD from a responsive browser UI:

- Product list
- Add product
- Edit product
- Delete product with confirmation modal
- Search products
- Sort by price or name
- Pagination
- Empty state
- Success and error alerts
- Currency formatting
- Loading spinner on form submit

Product fields:

- `Uuid`
- `Name`
- `Price`
- `Description`
- `CreatedAt`

## Screenshots

### Product List

![Product List](screenshots/list-page.png)

### Add Product

![Add Product](screenshots/create-page.png)

### Edit Product

![Edit Product](screenshots/edit-page.png)

## Technologies Used

- ASP.NET Core MVC 10
- .NET SDK 10
- Dapper
- Microsoft.Data.SqlClient
- SQL Server 2022 Developer Edition
- Bootstrap 5
- Bootstrap Icons, included locally for offline use
- HTML, CSS, JavaScript, and jQuery validation

## Architecture

The project keeps SQL out of MVC controllers.

- `Controllers` handle HTTP requests and UI flow.
- `Services` contain application logic.
- `Repositories` contain Dapper SQL queries.
- `Models` contain product data and validation attributes.
- `Views` contain Razor UI pages.

Main project structure:

```text
ProductManagement.sln
database/create-database.sql
src/ProductManagement.Web/
  Controllers/
  Data/
  Models/
  Repositories/
  Services/
  ViewModels/
  Views/
  wwwroot/
screenshots/
```

## Prerequisites

Install these before running the project:

- .NET SDK 10
- SQL Server 2022 Developer Edition
- SQL Server command-line tools, `sqlcmd`

Node.js and npm are not required to run this project. Bootstrap Icons are already included in `src/ProductManagement.Web/wwwroot/lib/bootstrap-icons`.

Check .NET:

```bash
dotnet --info
```

Check `sqlcmd`:

```bash
sqlcmd -?
```

## SQL Server Setup On Ubuntu 22.04

Import Microsoft package key:

```bash
curl https://packages.microsoft.com/keys/microsoft.asc | sudo apt-key add -
```

Add SQL Server 2022 repository:

```bash
curl https://packages.microsoft.com/config/ubuntu/22.04/mssql-server-2022.list | sudo tee /etc/apt/sources.list.d/mssql-server-2022.list
```

Install SQL Server:

```bash
sudo apt update -y
sudo apt install -y mssql-server
```

Configure SQL Server:

```bash
sudo /opt/mssql/bin/mssql-conf setup
```

Choose Developer Edition and set an `sa` password.

Check service status:

```bash
systemctl status mssql-server
```

Install SQL Server tools:

```bash
curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list | sudo tee /etc/apt/sources.list.d/msprod.list
sudo apt update -y
sudo apt install mssql-tools18 unixodbc-dev -y
```

Add `sqlcmd` to PATH:

```bash
echo 'export PATH="$PATH:/opt/mssql-tools18/bin"' >> ~/.bashrc
source ~/.bashrc
```

Test SQL Server connection:

```bash
sqlcmd -S localhost -U sa -P 'YourStrongPassword' -C
```

Inside `sqlcmd`, run:

```sql
SELECT @@VERSION;
GO
```

## Database Setup

This project uses database name:

```text
qhrm_product_management
```

Create the database and `Products` table:

```bash
sqlcmd -S localhost -U sa -P 'YourStrongPassword' -C -i database/create-database.sql
```

The database script is located at:

```text
database/create-database.sql
```

## Connection String

The application connection string is configured in:

```text
src/ProductManagement.Web/appsettings.json
```

Default format:

```text
Server=localhost,1433;Database=qhrm_product_management;User Id=sa;Password=YourStrongPassword;TrustServerCertificate=True;MultipleActiveResultSets=True
```

Update the password in `appsettings.json` if your local SQL Server `sa` password is different.

## How To Run After Cloning

Clone the repository:

```bash
git clone <repository-url>
cd Qutiq-Assignment
```

Restore packages:

```bash
dotnet restore
```

Create the database:

```bash
sqlcmd -S localhost -U sa -P 'YourStrongPassword' -C -i database/create-database.sql
```

Build the solution:

```bash
dotnet build ProductManagement.sln
```

Run the web application:

```bash
dotnet run --project src/ProductManagement.Web/ProductManagement.Web.csproj
```

Open the application in a browser:

```text
http://localhost:5088
```

## Manual Testing Guide

Use this checklist to verify the assignment after running the project.

1. Open `http://localhost:5088`.
2. Confirm the product list page loads.
3. Click `Add Product`.
4. Try submitting an empty form and confirm validation messages show.
5. Add a product with name, price, and description.
6. Confirm the app redirects to the product list and shows a success alert.
7. Search by product name or description.
8. Sort by price low to high and high to low.
9. Click edit icon and update product details.
10. Confirm the updated product appears in the list.
11. Click delete icon.
12. Confirm the delete modal asks for confirmation.
13. Delete the product and confirm the success alert appears.
14. Delete or filter products until no records match and confirm the empty state appears.
15. Resize the browser or use mobile view and confirm the responsive card layout works.

## Optional DBeaver Setup

Install DBeaver Community Edition:

```bash
sudo snap install dbeaver-ce --classic
```

Open DBeaver:

```bash
dbeaver-ce
```

Connection settings:

```text
Database: SQL Server
Host: localhost
Port: 1433
Authentication: SQL Server Authentication
Username: sa
Password: YourStrongPassword
Database: qhrm_product_management
```

## Notes For Reviewer

- The project uses Dapper for data access.
- SQL queries are kept in the repository layer, not controllers.
- Bootstrap Icons are included locally under `wwwroot/lib/bootstrap-icons`, so the UI icons work without internet access and no npm install is needed.
- The delete operation uses a Bootstrap confirmation modal.
- The UI uses the required assignment colors:
  - Background: `#F4F4F4`
  - Primary: `#00AEED`
  - Text: `#0F0F0F`
