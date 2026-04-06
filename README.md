# 🎓 Student Management System

## 📌 Overview

This project is a **Student Management System Web API** built using **ASP.NET Core**.
It provides CRUD operations for managing student data with secure access using JWT authentication.

---

## 🚀 Features

* ✅ Get all students
* ✅ Add new student
* ✅ Update student details
* ✅ Delete student
* 🔐 JWT Authentication (secure APIs)
* ⚠️ Global Exception Handling (Middleware)
* 📊 Swagger API Documentation
* 🧱 Layered Architecture (Controller → Service → Repository)
* ✔ Input Validation using Data Annotations

---

## 🛠️ Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* Swagger (OpenAPI)

---

## 📂 Project Structure

StudentAPI/
│
├── Controllers/
├── Services/
├── Repository/
├── Models/
├── Data/
├── Middleware/

---

## 📊 API Endpoints

| Method | Endpoint          | Description      |
| ------ | ----------------- | ---------------- |
| GET    | /api/student      | Get all students |
| POST   | /api/student      | Add new student  |
| PUT    | /api/student      | Update student   |
| DELETE | /api/student/{id} | Delete student   |

---

## 🧪 Validation

* Name is required
* Email must be valid
* Age must be between 18–60
* Course is required


---
