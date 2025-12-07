# E-Commerce Store - Quick Start Guide

## 🚀 Start the Application

### Method 1: Debug (Recommended for Development)
1. Open VS Code
2. Press `Ctrl+Shift+D` (Windows/Linux) or `Cmd+Shift+D` (Mac)
3. Click **"Run All"** button at the top
4. Both BackEnd and FrontEnd will start automatically

### Method 2: Terminal (Two Windows)

**Window 1 - Backend API:**
```bash
cd /workspaces/dotnet-codespaces/SampleApp
dotnet watch run --project BackEnd/BackEnd.csproj
```
✅ API runs on: `http://localhost:8080`
📚 API Docs: `http://localhost:8080/scalar`

**Window 2 - Frontend Website:**
```bash
cd /workspaces/dotnet-codespaces/SampleApp
dotnet watch run --project FrontEnd/FrontEnd.csproj
```
✅ Website runs on: `http://localhost:8081`

## 📍 Access the Application

- **Website**: http://localhost:8081
- **API**: http://localhost:8080
- **API Documentation**: http://localhost:8080/scalar

## 🛍️ Test the Features

### Home Page
- Visit `http://localhost:8081/`
- Click "Shop Now" to browse products

### Products Page
- Visit `http://localhost:8081/products`
- See 5 sample products (Laptop, Keyboard, Mouse, Monitor, Headphones)
- Each product shows name, description, price, and stock

### Orders Page
- Visit `http://localhost:8081/orders`
- View order history (currently will show sample data from API)
- Expand orders to see items detail

### Shopping Cart
- Visit `http://localhost:8081/cart`
- Cart UI is ready (backend integration coming soon)

## 📦 Sample Data

The application comes with 5 pre-seeded products:
1. **Laptop** - $999.99 (10 in stock)
2. **Keyboard** - $149.99 (50 in stock)
3. **Mouse** - $49.99 (100 in stock)
4. **Monitor** - $399.99 (25 in stock)
5. **Headphones** - $199.99 (40 in stock)

## 🔧 Database

- **Type**: SQLite
- **File**: `ecommerce.db` (auto-created in BackEnd folder)
- **Auto-initialized**: Yes, on first run
- **Tables**: Products, Orders, OrderItems

## 📝 File Changes Made

### Backend
- ✅ Added SQLite + Entity Framework Core packages
- ✅ Created Models: Product, Order, OrderItem
- ✅ Created DbContext with seed data
- ✅ Added 6 RESTful API endpoints
- ✅ Configured CORS for frontend communication

### Frontend
- ✅ Created data models (Product, Order)
- ✅ Created ECommerceService for API calls
- ✅ Built Products page with product listing
- ✅ Built Orders page with order history
- ✅ Built Cart page (UI ready)
- ✅ Updated Home page with branding
- ✅ Updated navigation menu with links

## 🐛 Troubleshooting

| Problem | Solution |
|---------|----------|
| Port 8080/8081 already in use | Change port in `launchSettings.json` |
| Can't find `ecommerce.db` | It will be created automatically on first run |
| Frontend can't connect to API | Ensure BackEnd is running on port 8080 |
| Hot reload not working | Close terminal and restart with `dotnet watch run` |

## 📚 Next Steps

1. Implement shopping cart persistence (SessionStorage/LocalStorage)
2. Add checkout functionality
3. Create user authentication
4. Add payment processing
5. Build admin dashboard
6. Add product search and filters

## 🎯 Architecture

```
HTTP Request Flow:
┌─────────────┐
│  Browser    │
├─────────────┤
│  FrontEnd   │ (Blazor Server on 8081)
├─────────────┤
│  ECommerceService (HttpClient)
├─────────────┤
│   API       │ (ASP.NET Core on 8080)
├─────────────┤
│  SQLite DB  │ (ecommerce.db)
└─────────────┘
```

---

**Happy Shopping! 🛒**
