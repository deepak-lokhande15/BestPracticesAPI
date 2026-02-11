# BestPracticesAPI

A simple ASP.NET Core Web API project that demonstrates CRUD operations using Entity Framework Core and RESTful API design principles.

## 🚀 Features

- ASP.NET Core Web API
- Entity Framework Core
- Async/Await support
- RESTful endpoints
- Proper HTTP status codes
- Model validation
- Attribute routing
- Dependency Injection

## 📂 Project Structure

- Controllers → API endpoints
- Models → Entity models
- Data → DbContext configuration

## 📌 API Endpoints

### Get All Students
GET /api/students

### Get Student by ID
GET /api/students/{id}

### Create Student
POST /api/students

### Update Student
PUT /api/students?id={id}

### Delete Student
DELETE /api/students/{id}

## 🧠 Technologies Used

- .NET 8 (or your current version)
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (or your configured database)

## ▶️ Running the Project

1. Clone the repository
2. Update the connection string in appsettings.json
3. Run migrations (if applicable)
4. Start the project:

