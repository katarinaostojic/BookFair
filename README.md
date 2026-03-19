# Book Fair Management System

A desktop application for managing a book fair, developed as a project for the course **Fundamentals of Information Systems and Software Engineering (OISISI)** at the Faculty of Technical Sciences, 2025/2026.

## Team
Katarina Ostojić

Nenad Veselinović

## Technology Stack

- **Language:** C#
- **UI Framework:** WPF (Windows Presentation Foundation)
- **Architecture:** MVC (Model-View-Controller)
- **Persistence:** CSV file serialization
- **Version Control:** Git / GitHub

## Project Structure

```
BookFair.sln
├── BookFair.Core/         # Models, serialization, storage, observer pattern
├── BookFair.Console/      # Console application (Homework 1 – CRUD via terminal)
└── BookFair.WPF/          # WPF desktop application (Homework 2 – full GUI)
```

## How to Run

1. Clone the repository.
2. Open `BookFair.sln` in Visual Studio.
3. Set `BookFair.WPF` as the startup project.
4. Build and run (`F5`).

Data is automatically loaded from CSV files in `BookFair.Core/Data/` on startup and saved on exit.

## Features

### Core Entities
- **Visitor** – membership card, status (Regular / VIP), wish list, purchase history
- **Author** – personal details, years of experience, book list
- **Book** – ISBN, genre, price, author, publisher
- **Purchase** – visitor, book, date, rating (1–5), comment
- **Publisher** – code, name, head of publisher, author and book lists
- **Address** – street, number, city, country

### Application Features
- Main window with Visitors, Authors and Books tabs
- Menu Bar, Toolbar, Status Bar
- Add, Edit and Delete dialogs for all entities
- Wish list management (add, remove, convert to purchase)
- Purchase management (record and cancel purchases)
- Text search for visitors, authors and books
- Sorting by multiple columns (ascending / descending)
- Pagination (up to 16 entities per page)
- Publisher management window (head assignment, author and book views)
- Cross-entity queries:
  - Visitors who have books by a given author on their wish list
  - Authors whose books a given visitor has on their wish list
  - Compare visitors by two books (wish list / purchase conditions)
- Localization: **Serbian** and **English** (switchable at runtime)
