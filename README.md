**Campus Events & Workshops Management System**

- Prerequisites: Visual Studio 2022, .NET 8 SDK, SQL Server (or LocalDB).

- Database setup:

	1. Check the connection string `DefaultConnection` in `appsettings.json`.
	   For LocalDB use `Server=(localdb)\\MSSQLLocalDB;Database=CampusEvents;Trusted_Connection=True;TrustServerCertificate=True`.
	2. In **Package Manager Console** run `Add-Migration InitialCreate` (only the first time).
	3. Run the app. The database, roles, demo accounts, categories and sample events are created automatically.

- How to run:

	1. Open `CampusEvents.csproj`
	2. Press **F5** (or **Ctrl+F5**).

- Demo accounts:

	| Role | Email | Password |
	|---|---|---|
	| Administrator | admin@campus.edu | Admin@123 |
	| Organizer | org@campus.edu | Org@123 |
	| Student | student@campus.edu | Student@123 |
	
- Which pages each role can access:

	| URL | Who |
	|---|---|
	| `/Index`, `/Events/Index`, `/Events/Details/{id}` | Everyone |
	| `/Account/Login`, `/Account/Register`, `/Account/Profile` | Account |
	| `/Student/MyRegistrations` | Student |
	| `/Organizer/Events` (+ Create, Edit), `/Organizer/Attendance?eventId=` | Organizer / Admin |	
	| `/Admin/Users`, `/Admin/Categories`, `/Admin/Reports` (dashboard) | Admin |
