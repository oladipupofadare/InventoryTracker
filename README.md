# InventoryTracker

InventoryTracker is a personal portfolio web application for managing products and stock levels. I am building it with C# and ASP.NET Core MVC to demonstrate current software development skills in web applications, databases, validation, and Git/GitHub.

The idea came from my SAIT practicum at WestRock, where I posted inbound and outbound inventories. This project turns that experience into a working inventory system.

## Technologies

- C#
- ASP.NET Core MVC on .NET 10
- Entity Framework Core
- SQLite and SQL
- HTML and CSS
- Git and GitHub
- Visual Studio Code

## Features built so far

- View a list of products
- Add, edit, view details for, and delete products
- Search by SKU, product name, or category
- Prevent duplicate SKUs, including lowercase duplicates
- Show low-stock and in-stock status
- Calculate the stock value for a product
- Store products and inventory transactions in a relational database
- Enforce unique SKUs with a database index

## Database design

The application currently has two main tables:

- *Products* — SKU, name, category, quantity on hand, reorder level, and unit price
- *InventoryTransactions* — product, inbound/outbound transaction type, quantity, transaction date, and notes

## How to run locally

You need the .NET 10 SDK installed.

dotnet ef database update
    dotnet run

Then open the local address shown in the terminal and go to /Products.

## Planned next

- Post inbound stock and increase quantity on hand
- Post outbound stock and decrease quantity on hand
- Block outbound posting when there is not enough stock
- Show transaction history for each product
- Add a dashboard for total products, total units, and low-stock items
- Add tests and deploy a live demo

## Project status

This is an active personal portfolio project. The product-management pages are built and browser-tested. Inbound/outbound stock posting and transaction history are the next planned features.

Built by Oladipupo Fadare, a Calgary-based junior software developer.