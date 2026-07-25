# 🚗 Car Rental Management System

A Full Stack Car Rental Management System built using **ASP.NET Core Web API** and **Angular** following enterprise-level architecture and best practices.

---

## 📌 Project Overview

The Car Rental Management System allows customers to browse available cars, book rentals, manage bookings, write reviews, maintain wishlists, and apply coupons. Administrators can manage cars, brands, categories, locations, bookings, users, and dashboard statistics.

This project follows clean architecture principles using Repository Pattern, Service Layer, DTOs, JWT Authentication, and Role-Based Authorization.

---

# ✨ Features

## 👤 Authentication
- User Registration
- User Login
- JWT Authentication
- Role-Based Authorization
- Identity Integration

---

## 🚘 Car Management

- Add Car
- Update Car
- Delete Car
- View All Cars
- Car Details
- Pagination
- Search & Filtering
- Sorting
- Image Upload

---

## 📅 Booking Management

- Book a Car
- Update Booking
- Cancel Booking
- Booking History
- Booking Availability Check
- User Booking History

---

## ❤️ Wishlist

- Add to Wishlist
- Remove from Wishlist
- View User Wishlist

---

## ⭐ Reviews

- Add Review
- Update Review
- Delete Review
- Average Rating
- Reviews by Car

---

## 🎁 Coupons

- Create Coupon
- Update Coupon
- Delete Coupon
- Validate Coupon

---

## 📊 Dashboard

- Booking Statistics
- Revenue Statistics
- Top Rated Cars
- Total Cars
- Total Users
- Total Bookings

---

## 🏗 Architecture

The project follows a layered architecture.

```
Client (Angular)

        │

        ▼

ASP.NET Core Web API

        │

Service Layer

        │

Repository Layer

        │

Entity Framework Core

        │

SQL Server
```

---

# 📂 Project Structure

```
CarRentalSystem
│
├── CarRental.API
│
├── CarRental.Business
│
├── CarRental.DataAccess
│
├── CarRental.Models
│
├── CarRental.Utility
│
└── CarRentalSystem.sln
```

---

# 🛠 Tech Stack

## Backend

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- JWT Authentication
- Repository Pattern
- Service Layer
- Dependency Injection
- REST API

---

## Frontend

- Angular
- TypeScript
- Bootstrap
- HTML5
- CSS3
- RxJS

---

## Tools

- Visual Studio 2022
- Visual Studio Code
- SQL Server Management Studio
- Git
- GitHub
- Postman / Swagger

---

# 🔐 Security

- JWT Authentication
- Role-Based Authorization
- Identity Framework
- Password Hashing
- Protected APIs
- Secure Middleware

---

# 📖 API Modules

- Authentication
- Brands
- Categories
- Locations
- Cars
- Bookings
- Reviews
- Wishlist
- Coupons
- Dashboard

---

# 🚀 Backend Features

- Repository Pattern
- Service Layer
- DTOs
- Pagination
- Search
- Filtering
- Sorting
- Global Exception Handling
- Image Upload
- Logging
- Dependency Injection
- Async Programming

---

# 💻 Getting Started

## Clone Repository

```bash
git clone https://github.com/Vraj2309/CarRentalSystem.git
```

---

## Open Solution

```
CarRentalSystem.sln
```

---

## Configure Database

Update **appsettings.json**

```json
"ConnectionStrings": {
  "DefaultConnection": "YOUR_CONNECTION_STRING"
}
```

---

## Apply Migrations

```bash
Update-Database
```

or

```bash
dotnet ef database update
```

---

## Run API

```
https://localhost:7204/swagger
```

---

# 📸 Screenshots

### Swagger API

> Screenshots will be added after frontend completion.

---

# 🔄 Current Progress

## ✅ Backend

- Authentication
- JWT
- Authorization
- Brands
- Categories
- Locations
- Cars
- Bookings
- Reviews
- Wishlist
- Coupons
- Dashboard APIs

## 🚧 Frontend

Angular Frontend Development (In Progress)

---

# 📈 Future Enhancements

- Online Payment Integration
- Email Notifications
- Booking Invoice
- Admin Dashboard Charts
- Google Maps Integration
- Azure Deployment
- Docker Support
- CI/CD Pipeline

---

# 👨‍💻 Author

**Vraj Patel**

- GitHub: https://github.com/Vraj2309
- LinkedIn: https://www.linkedin.com/in/vraj-patel2309/

---

# ⭐ Support

If you found this project helpful, consider giving it a ⭐ on GitHub.
