# TechTest – ASP.NET MVC / EF Core

## 🎯 Objectif du projet

Ce projet a pour objectif de démontrer :

- la mise en place de **migrations Entity Framework Core**
- la création et l’initialisation d’une **base de données SQLite**
- le développement d’une application **ASP.NET Core MVC** avec des **vues Razor**
- la mise en œuvre d’un **CRUD complet** (Create, Read, Update, Delete)
- une structuration claire et maintenable du projet

L’application permet de gérer une liste de tâches (*TaskItems*).

---

## 🧰 Technologies utilisées

- **.NET 8 (LTS)**
- **ASP.NET Core MVC**
- **Entity Framework Core 8**
- **SQLite**
- **Razor Views**
- **C#**
- **Visual Studio Code**

---

## ▶️ Lancer le projet en local

### Prérequis
- .NET SDK 8
- ASP.NET Core Runtime 8

Vérification :
```bash
dotnet --version
dotnet --list-runtimes
```

Installation et exécution

Restaurer les dépendances :
```bash
dotnet restore
```

Appliquer les migrations et créer la base SQLite :
```bash
dotnet tool run dotnet-ef database update
```

La base app.db est créée automatiquement à la racine du projet.

Lancer l’application :
```bash
dotnet run
```

Ouvrir le navigateur :

http://localhost:5018/TaskItems


🗂️ Structure du projet
```bash
TechTest
│
├── Controllers
│   └── TaskItemsController.cs
│
├── Models
│   └── TaskItem.cs
│
├── Data
│   └── AppDbContext.cs
│
├── Views
│   ├── TaskItems
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   └── Shared
│       └── _Layout.cshtml
│
├── Migrations
│   └── (migrations EF Core)
│
├── appsettings.json
├── Program.cs
└── README.md
```

🏗️ Schéma de l’architecture
```bash
┌──────────────┐
│   Browser    │
│ (Razor Views)│
└───────▲──────┘
        │
        ▼
┌────────────────────┐
│  Controllers (MVC) │
│ TaskItemsController│
└───────▲────────────┘
        │
        ▼
┌────────────────────┐
│   DbContext        │
│  AppDbContext      │
└───────▲────────────┘
        │
        ▼
┌────────────────────┐
│   SQLite Database  │
│      app.db        │
└────────────────────┘
```

✅ Fonctionnalités implémentées

- Liste des tâches

- Création d’une tâche

- Modification d’une tâche

- Suppression d’une tâche

- Consultation du détail d’une tâche