# E-Commerce Store - ASP.NET Core + Blazor

A basic e-commerce website built with **ASP.NET Core** (BackEnd API) and **Blazor Server** (FrontEnd UI), using **SQLite** for the database.

## Project Structure

```
SampleApp/
├── BackEnd/          # ASP.NET Core API
│   ├── Models/       # Product, Order, OrderItem
│   ├── Data/         # DbContext and database
│   └── Program.cs    # API endpoints
│
└── FrontEnd/         # Blazor Server
    ├── Data/         # Models (Product, Order)
    ├── Services/     # ECommerceService (API client)
    ├── Pages/        # Razor components (Products, Orders, Cart)
    └── Shared/       # Layout components
```

## Features

### Backend (ASP.NET Core Minimal APIs)
- **Product Management**: CRUD operations for products
- **Order Management**: Create and retrieve orders with items
- **Stock Management**: Update product stock levels
- **RESTful API**: Built with minimal APIs
- **OpenAPI Documentation**: Scalar UI for API testing
- **SQLite Database**: Persistent data storage with sample products

### Frontend (Blazor Server)
- **Home Page**: Welcome page with featured categories
- **Products Page**: Browse all products with images and pricing
- **Orders Page**: View order history with details
- **Shopping Cart**: Cart management (UI framework ready)
- **Responsive Design**: Bootstrap 5 styling
- **Real-time API Integration**: Async HTTP calls to backend

## Getting Started

### Prerequisites
- .NET 10 SDK
- Visual Studio Code with C# extension (recommended)

### Running the Application

#### Option 1: Run Both Services (Recommended)

**Terminal 1 - Backend API:**
```bash
cd SampleApp
dotnet run --project BackEnd/BackEnd.csproj
```
The API will be available at `http://localhost:8080`
- API Documentation: `http://localhost:8080/scalar`

**Terminal 2 - Frontend:**
```bash
cd SampleApp
dotnet run --project FrontEnd/FrontEnd.csproj
```
The website will be available at `http://localhost:8081`

#### Option 2: Using Watch Mode (Hot Reload)

**Terminal 1:**
```bash
cd SampleApp
dotnet watch run --project BackEnd/BackEnd.csproj
```

**Terminal 2:**
```bash
cd SampleApp
dotnet watch run --project FrontEnd/FrontEnd.csproj
```

#### Option 3: VS Code Debug (Run All)
1. Open VS Code
2. Press `Ctrl+Shift+D` (or `Cmd+Shift+D`)
3. Click "Run All" from the dropdown

## Database

### SQLite Database
- **Location**: `ecommerce.db` (created in the BackEnd project root)
- **Auto-initialization**: Database is created automatically on first run
- **Seed Data**: 5 sample products included

### Tables
- **Products**: name, description, price, stock, imageUrl
- **Orders**: customer info, order date, total amount, status
- **OrderItems**: products in orders, quantities, pricing

## API Endpoints

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID

### Orders
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order
- `PUT /api/products/{id}/stock` - Update product stock

## Frontend Pages

| Page | URL | Description |
|------|-----|-------------|
| Home | `/` | Welcome page with store features |
| Products | `/products` | Product catalog with images and pricing |
| Orders | `/orders` | Order history and details |
| Cart | `/cart` | Shopping cart (UI ready) |

## Technologies Used

- **Backend**: ASP.NET Core 10, Entity Framework Core
- **Frontend**: Blazor Server, Bootstrap 5
- **Database**: SQLite
- **API Documentation**: Scalar
- **Language**: C# 13

## Next Steps / Future Enhancements

1. **Cart Persistence**: Implement session/local storage for shopping cart
2. **Authentication**: Add user login/registration
3. **Payment Integration**: Integrate payment processing
4. **Inventory Management**: Real-time stock updates
5. **Admin Panel**: Product and order management
6. **Search & Filtering**: Advanced product search
7. **Reviews & Ratings**: Customer product reviews
8. **Email Notifications**: Order confirmation emails

## Troubleshooting

### Port Already in Use
If ports 8080 or 8081 are already in use, modify the port in `Properties/launchSettings.json` for each project.

### Database Not Found
The database is created automatically in the `BackEnd` directory. If you have issues, delete `ecommerce.db` and restart the application.

### CORS Issues
The backend allows all origins (CORS policy "AllowAll") for development. Update `Program.cs` in BackEnd for production use.

## Building for Production

```bash
# Build Backend
dotnet publish BackEnd/BackEnd.csproj -c Release

# Build Frontend
dotnet publish FrontEnd/FrontEnd.csproj -c Release
```

## License
This project is for educational purposes.
