# 🛒 Mulla E-Commerce

<div align="center">

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-11.0-239120?style=for-the-badge&logo=csharp)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-Core-512BD4?style=for-the-badge)
![CSS](https://img.shields.io/badge/CSS-50%25-1572B6?style=for-the-badge&logo=css3)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

**A full-featured e-commerce web application built with ASP.NET Core MVC, Entity Framework Core, and modern frontend technologies.**

</div>

---

## 📌 Overview

**Mulla E-Commerce** is a complete online shopping platform developed using the ASP.NET Core MVC architecture. It follows clean separation of concerns with dedicated Controllers, Models, Views, and Data layers. The project includes product management, a shopping experience, and a responsive frontend styled with custom CSS and JavaScript.

---

## ✨ Features

- 🛍️ Product listing and detail pages
- 🗂️ Category-based product organization
- 🛒 Shopping cart functionality
- 👤 User authentication and authorization
- 🗄️ Database management via Entity Framework Core with Migrations
- 📱 Responsive design with custom CSS and JavaScript
- ⚙️ Admin-side product and order management
- 🔒 Secure routing and data handling via ASP.NET Core pipeline

---

## 🗂️ Project Structure
Mulla-E-Commerce/
│
├── Controllers/          # MVC Controllers (routing & logic)
├── Models/               # Data models and view models
├── Views/                # Razor (.cshtml) view templates
├── Data/                 # DbContext and data access layer
├── Migrations/           # Entity Framework Core migrations
├── wwwroot/              # Static files (CSS, JS, images)
│   ├── css/
│   ├── js/
│   └── images/
│
├── Program.cs            # Application entry point & middleware
├── appsettings.json      # App configuration & connection string
├── E_Commerce_Website.csproj   # Project file
└── E_Commerce_Website.sln      # Solution file

---

## 🚀 Getting Started

### Prerequisites

- [.NET SDK 7.0+](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- SQL Server or SQL Server Express (LocalDB works fine)

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/rmezanur521-boop/Mulla-E-Commerce-.git
cd Mulla-E-Commerce-
```

**2. Configure the connection string**

Open `appsettings.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MullaECommerce;Trusted_Connection=True;"
  }
}
```

**3. Apply database migrations**
```bash
dotnet ef database update
```

**4. Run the application**
```bash
dotnet run
```

**5. Open in browser**
https://localhost:5001

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 7+) |
| Language | C# 11 |
| ORM | Entity Framework Core |
| Frontend | HTML5, CSS3, JavaScript |
| Styling | Custom CSS (50%), Bootstrap |
| Database | SQL Server / LocalDB |
| IDE | Visual Studio 2022 |

---

## 📊 Language Breakdown

| Language | Usage |
|---|---|
| CSS | 50.3% |
| HTML | 29.0% |
| C# | 11.0% |
| JavaScript | 9.7% |

---

## 📄 License

This project is licensed under the **MIT License**.

---

## 👨‍💻 Author

**Mezanur Rahman**
GitHub: [@rmezanur521-boop](https://github.com/rmezanur521-boop)

> *Mulla E-Commerce — Shop Smart, Shop Easy*
