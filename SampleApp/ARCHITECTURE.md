# E-Commerce Store Architecture

## System Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                         User Browser                             │
│                    (http://localhost:8081)                       │
└────────────────────────────┬────────────────────────────────────┘
                             │
                   HTTP/HTTPS Requests
                             │
┌────────────────────────────▼────────────────────────────────────┐
│                    Blazor Server (FrontEnd)                      │
│                    ASP.NET Core 10                               │
├─────────────────────────────────────────────────────────────────┤
│                        Pages                                     │
│  ┌──────────┬──────────┬──────────┬──────────────────────┐      │
│  │  Home    │ Products │  Orders  │  Shopping Cart       │      │
│  │  /       │ /        │  /       │  /cart               │      │
│  └──────────┴──────────┴──────────┴──────────────────────┘      │
│                                                                   │
│  ECommerceService (HttpClient)                                  │
│  └─ GetProductsAsync()                                          │
│  └─ GetOrdersAsync()                                            │
│  └─ CreateOrderAsync()                                          │
│  └─ UpdateProductStockAsync()                                   │
└────────────────────────────┬────────────────────────────────────┘
                             │
              HTTP REST API Calls (JSON)
                             │
┌────────────────────────────▼────────────────────────────────────┐
│                  ASP.NET Core API (BackEnd)                      │
│              Minimal APIs on port 8080                           │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Routes:                                                         │
│  ┌─────────────────────────────────────────────────────┐        │
│  │ GET    /api/products           → List all products │        │
│  │ GET    /api/products/{id}      → Get product       │        │
│  │ GET    /api/orders             → List all orders   │        │
│  │ GET    /api/orders/{id}        → Get order details │        │
│  │ POST   /api/orders             → Create order      │        │
│  │ PUT    /api/products/{id}/stock→ Update stock      │        │
│  └─────────────────────────────────────────────────────┘        │
│                                                                   │
│  DbContext (Entity Framework Core)                              │
│  └─ AppDbContext                                                │
│     ├─ DbSet<Product>                                          │
│     ├─ DbSet<Order>                                            │
│     └─ DbSet<OrderItem>                                        │
└────────────────────────────┬────────────────────────────────────┘
                             │
                    LINQ to SQL Queries
                             │
┌────────────────────────────▼────────────────────────────────────┐
│                      SQLite Database                             │
│                  (ecommerce.db)                                  │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Tables:                                                         │
│  ┌──────────────┐  ┌──────────────┐  ┌─────────────────┐       │
│  │   Products   │  │    Orders    │  │   OrderItems    │       │
│  ├──────────────┤  ├──────────────┤  ├─────────────────┤       │
│  │ Id (PK)      │  │ Id (PK)      │  │ Id (PK)         │       │
│  │ Name         │  │ OrderDate    │  │ OrderId (FK)    │       │
│  │ Description  │  │ CustomerName │  │ ProductId (FK)  │       │
│  │ Price        │  │ CustomerEmail│  │ Quantity        │       │
│  │ Stock        │  │ TotalAmount  │  │ Price           │       │
│  │ ImageUrl     │  │ Status       │  │                 │       │
│  └──────────────┘  └──────────────┘  └─────────────────┘       │
│                                                                   │
│  Sample Data:                                                    │
│  • 5 Products (Laptop, Keyboard, Mouse, Monitor, Headphones)   │
│  • Ready for Orders insertion                                    │
│                                                                   │
└─────────────────────────────────────────────────────────────────┘
```

## Component Relationships

```
┌──────────────────────────────┐
│   FrontEnd (Port 8081)       │
├──────────────────────────────┤
│ Index.razor (Home)           │
│ Products.razor               │─────┐
│ Orders.razor                 │─────┼───┐
│ Cart.razor                   │─────┼───┼─┐
│ NavMenu.razor (Navigation)   │─────┘   │ │
│ ECommerceService             │─────────┘ │
│ (HttpClient)                 │───────────┘
└──────────────────────────────┘
        │
        │ HTTP Calls
        │
        ▼
┌──────────────────────────────┐
│   BackEnd API (Port 8080)    │
├──────────────────────────────┤
│ Program.cs (Routes)          │
│ Models/                       │
│ ├─ Product                   │
│ ├─ Order                     │
│ └─ OrderItem                 │
│ Data/AppDbContext.cs         │
└──────────────────────────────┘
        │
        │ LINQ to SQL
        │
        ▼
┌──────────────────────────────┐
│   SQLite Database            │
│   (ecommerce.db)             │
├──────────────────────────────┤
│ Products Table               │
│ Orders Table                 │
│ OrderItems Table             │
└──────────────────────────────┘
```

## Data Models Relationship

```
┌─────────────────┐
│    Product      │
├─────────────────┤
│ Id (PK)         │
│ Name            │
│ Description     │
│ Price           │
│ Stock           │
│ ImageUrl        │
└────────┬────────┘
         │ 1
         │ ◇────────────────┐
         │                  │ *
         │               ┌──▼──────────────┐
         │               │   OrderItem     │
         │               ├─────────────────┤
         │               │ Id (PK)         │
         │               │ OrderId (FK)    │
         │               │ ProductId (FK)──┤──► (references Product)
         │               │ Quantity        │
         │               │ Price           │
         │               └────────┬────────┘
         │                        │ *
         │                        │ ◇────────────────┐
         │                        │                  │ 1
         │                    ┌───▼──────────────┐
         │                    │     Order        │
         │                    ├─────────────────┤
         │                    │ Id (PK)         │
         │                    │ OrderDate       │
         │                    │ CustomerName    │
         │                    │ CustomerEmail   │
         │                    │ TotalAmount     │
         │                    │ Status (Enum)   │
         │                    │ Items (List)    │
         │                    └─────────────────┘
         │
         └──────────────── (1-to-Many)
```

## API Request/Response Flow

```
┌─────────────────────────────┐
│ Browser Request             │
│ GET /products               │
└──────────────┬──────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│ Blazor Component (Products.razor)       │
│ OnInitializedAsync() {                  │
│   products = await service.             │
│     GetProductsAsync();                 │
│ }                                       │
└──────────────┬──────────────────────────┘
               │
               ▼
┌──────────────────────────────────────────────┐
│ ECommerceService                             │
│ public async Task<List<Product>>             │
│   GetProductsAsync() {                       │
│   return await _httpClient.GetFromJsonAsync  │
│     <List<Product>>(API_BASE + "/products") │
│ }                                            │
└──────────────┬───────────────────────────────┘
               │
               ▼ HTTP GET
┌──────────────────────────────┐
│ BackEnd API Endpoint         │
│ app.MapGet("/api/products",  │
│   async (AppDbContext db) => │
│   await db.Products          │
│     .ToListAsync()           │
│ )                            │
└──────────────┬───────────────┘
               │
               ▼ LINQ to SQL
┌──────────────────────────────┐
│ Database Query               │
│ SELECT * FROM Products       │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│ SQLite Result Set            │
│ [Products List from DB]      │
└──────────────┬───────────────┘
               │
               ▼ JSON Serialized
┌──────────────────────────────┐
│ HTTP Response (200 OK)       │
│ [                            │
│   {"id":1,"name":"Laptop"..} │
│   {"id":2,"name":"Keyboard"} │
│   ...                        │
│ ]                            │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│ Blazor Deserializes JSON     │
│ List<Product> products       │
└──────────────┬───────────────┘
               │
               ▼
┌──────────────────────────────┐
│ Render HTML                  │
│ @foreach (var product        │
│   in products) { ... }       │
└──────────────────────────────┘
```

## Deployment Architecture (Future)

```
┌─────────────────────────────────────────────────┐
│           Cloud/Server Environment              │
├─────────────────────────────────────────────────┤
│                                                  │
│  ┌──────────────────────────────────┐          │
│  │   Load Balancer / Reverse Proxy   │          │
│  └────┬─────────────────────────┬───┘          │
│       │                         │              │
│  ┌────▼────────┐  ┌────────────▼───┐         │
│  │  FrontEnd    │  │   BackEnd      │         │
│  │ Blazor (SSL) │  │   API (SSL)    │         │
│  └────┬────────┘  └────────┬────────┘         │
│       │                     │                  │
│       └─────────┬───────────┘                 │
│                 │                             │
│          ┌──────▼────────┐                   │
│          │  SQL Database │                   │
│          │  (PostgreSQL) │                   │
│          └───────────────┘                   │
│                                              │
└──────────────────────────────────────────────┘
```

## File Organization

```
SampleApp/
├── BackEnd/
│   ├── Models/
│   │   ├── Product.cs .............. (id, name, price, stock)
│   │   ├── Order.cs ................ (customer info, status)
│   │   └── OrderItem.cs ............ (product qty, order link)
│   ├── Data/
│   │   └── AppDbContext.cs ......... (EF Core config + seed data)
│   ├── Program.cs .................. (API routes + SQLite setup)
│   ├── BackEnd.csproj .............. (Dependencies)
│   ├── appsettings.json ............ (Config)
│   └── ecommerce.db ................ (SQLite database - auto-created)
│
├── FrontEnd/
│   ├── Data/
│   │   ├── Product.cs .............. (Product model)
│   │   └── Order.cs ................ (Order/OrderItem models)
│   ├── Services/
│   │   └── ECommerceService.cs ..... (API client)
│   ├── Pages/
│   │   ├── Index.razor ............. (Home page)
│   │   ├── Products.razor .......... (Product listing)
│   │   ├── Orders.razor ............ (Order history)
│   │   └── Cart.razor .............. (Shopping cart)
│   ├── Shared/
│   │   ├── MainLayout.razor ........ (Master layout)
│   │   └── NavMenu.razor ........... (Navigation)
│   ├── Program.cs .................. (Service registration)
│   ├── FrontEnd.csproj ............. (Dependencies)
│   └── appsettings.json ............ (Config)
│
├── QUICKSTART.md ................... (Get started guide)
├── ECOMMERCE_README.md ............. (Full documentation)
└── IMPLEMENTATION_SUMMARY.md ....... (What was built)
```

---

**Ready to go live! 🚀**
