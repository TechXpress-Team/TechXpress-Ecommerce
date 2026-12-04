TechXpress
Full-stack electronics e-commerce web application built with ASP.NET Core 9.0 MVC using a 3-Tier Architecture (TechXpress.Data, TechXpress.Services, TechXpress.Web).

Tech Stack & Architecture
Data Layer (TechXpress.Data): Entity Framework Core, SQL Server, Repositories, Migrations, and DbSeeder.

Service Layer (TechXpress.Services): Business logic, service interfaces/implementations, and DTOs.

Web Layer (TechXpress.Web): ASP.NET Core MVC controllers, ViewModels, Razor views, and static files.

How to Run Locally
Configure DefaultConnection in TechXpress.Web/appsettings.json.

Apply database migrations: dotnet ef database update --project TechXpress.Data --startup-project TechXpress.Web

Run the app: dotnet run --project TechXpress.Web

Demo Accounts
Admin: admin@techxpress.com / Admin@123

Customer: sara@example.com

Team Members
Rana Bakr El-Sayed — Backend (Architecture, Data Layer & Seeding)

Ahmed Mohamed Tawakl — Backend (Services, Controllers & Security)

Sara Mohamed El-Husseiny — Frontend (Layout, Storefront & Products)

Mariam Sami Mostafa — Frontend (Cart, Checkout & Orders)

Ahmed Ibrahim Abdel-Samee — Frontend (Account, Support & Admin Dashboard)