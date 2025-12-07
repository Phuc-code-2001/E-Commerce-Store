# Troubleshooting Guide

## Common Issues & Solutions

### 🔴 Backend Won't Start

**Error: "Address already in use"**
```
error: Failed to bind to address http://127.0.0.1:8080: address already in use.
```

**Solution:**
1. Check what's using port 8080:
   ```bash
   lsof -i :8080
   ```

2. Kill the process:
   ```bash
   kill -9 <PID>
   ```

3. Or change the port in `BackEnd/Properties/launchSettings.json`:
   ```json
   "applicationUrl": "https://localhost:8443;http://localhost:9080"
   ```

---

**Error: "Unable to find package Microsoft.EntityFrameworkCore.Sqlite"**

**Solution:**
```bash
cd SampleApp/BackEnd
dotnet restore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

---

### 🔴 Frontend Won't Connect to Backend

**Error: "TypeError: fetch failed"** (in browser console)

**Solution:**
1. Verify BackEnd is running on port 8080:
   ```bash
   curl http://localhost:8080/api/products
   ```

2. Check CORS settings in `BackEnd/Program.cs` - should see `AllowAll`

3. Verify ECommerceService URL in `FrontEnd/Services/ECommerceService.cs`:
   ```csharp
   private const string API_BASE = "http://localhost:8080/api";
   ```

---

### 🔴 Database Issues

**Error: "SQLite database is locked"**

**Solution:**
1. Stop both applications
2. Delete `ecommerce.db` file
3. Restart BackEnd (will recreate database)

---

**Error: "Entity Framework migrations failed"**

**Solution:**
The application uses `EnsureCreated()` which doesn't require migrations:
```bash
# Just restart the BackEnd
dotnet run --project BackEnd/BackEnd.csproj
```

---

### 🔴 Hot Reload Not Working

**Issue: Changes not reflected when using `dotnet watch`**

**Solution:**
1. Stop the terminal (Ctrl+C)
2. Restart with watch:
   ```bash
   dotnet watch run --project FrontEnd/FrontEnd.csproj
   ```

3. Modify your file and save - it should auto-reload

---

### 🔴 Port Conflicts

**How to find what's using a port:**

Linux/Mac:
```bash
lsof -i :<port>
```

Windows (PowerShell):
```powershell
netstat -ano | findstr :<port>
```

**Kill a process:**
```bash
kill -9 <PID>           # Linux/Mac
taskkill /PID <PID> /F  # Windows
```

---

### 🔴 Build Errors

**Error: "CS1061: 'HttpContent' does not contain a definition"**

**Solution:**
Add this using statement in affected file:
```csharp
using System.Net.Http.Json;
```

---

**Error: "The type arguments cannot be inferred"**

**Solution:**
Explicitly specify generic type:
```csharp
// Wrong
var response = await _httpClient.PutAsJsonAsync(url, null);

// Correct
var response = await _httpClient.PutAsJsonAsync<object?>(url, null);
```

---

### 🔴 Data Not Showing

**Products/Orders page is empty**

**Solution 1: Check database creation**
```bash
# In BackEnd folder
ls -la ecommerce.db
```

**Solution 2: Restart BackEnd**
```bash
# Kill and restart
Ctrl+C
dotnet run --project BackEnd/BackEnd.csproj
```

**Solution 3: Delete and recreate database**
```bash
# Stop all apps
cd BackEnd
rm ecommerce.db
dotnet run
```

---

### 🔴 CORS Issues

**Error: "Access to XMLHttpRequest blocked by CORS policy"**

**Solution 1: Verify backend CORS is enabled**
In `BackEnd/Program.cs`:
```csharp
app.UseCors("AllowAll");  // Must be called
```

**Solution 2: Restart BackEnd**
Changes to CORS policy require restart

**Solution 3: Check browser console**
Look for exact error message with allowed origins

---

### 🔴 SSL/HTTPS Issues

**Error: "Insecure content blocked"**

**Solution:**
Use `http://` (not `https://`) for local development:
- FrontEnd: `http://localhost:8081`
- BackEnd: `http://localhost:8080`

---

### 🟡 Performance Issues

**Page Loading Slowly**

**Solution 1: Clear browser cache**
- F12 → Application → Clear storage
- Or open in Incognito/Private mode

**Solution 2: Check network tab**
- Open DevTools (F12)
- Network tab
- Check response times

**Solution 3: Check server logs**
- Watch terminal output for any errors

---

### 🟡 Missing Dependencies

**Error: "dotnet: command not found"**

**Solution:**
Install .NET SDK:
```bash
# Ubuntu/Debian
sudo apt-get install dotnet-sdk-10

# macOS
brew install dotnet

# Windows
# Download from https://dotnet.microsoft.com/download
```

---

## Testing Checklist

### Backend API
```bash
# Test connectivity
curl http://localhost:8080/scalar

# Test products endpoint
curl http://localhost:8080/api/products

# Test single product
curl http://localhost:8080/api/products/1

# Test orders endpoint
curl http://localhost:8080/api/orders
```

### Frontend
- [ ] Home page loads (`http://localhost:8081/`)
- [ ] Products page shows 5 products (`/products`)
- [ ] Orders page loads (`/orders`)
- [ ] Cart page loads (`/cart`)
- [ ] Navigation menu works (all links clickable)

### Database
- [ ] `ecommerce.db` file exists
- [ ] Can run `sqlite3 ecommerce.db ".tables"` and see `Products`, `Orders`, `OrderItems`

---

## Performance Tuning

### For Development
```bash
# Use hot reload for faster development
dotnet watch run --project BackEnd/BackEnd.csproj
```

### For Production
```bash
# Build with Release configuration
dotnet build -c Release
dotnet publish -c Release
```

---

## Browser DevTools Tips

### Check API Calls
1. Press F12 to open DevTools
2. Go to "Network" tab
3. Make a request on the website
4. Click the request to see:
   - Request headers
   - Response body
   - Response time

### Check Console for Errors
1. Press F12 to open DevTools
2. Go to "Console" tab
3. Look for red error messages
4. Check the full error message

### Check LocalStorage (Future cart feature)
1. Press F12 to open DevTools
2. Go to "Application" tab
3. Expand "Local Storage"
4. Select website URL

---

## Getting Help

### Check These Files First
1. `QUICKSTART.md` - How to run the app
2. `ECOMMERCE_README.md` - Full documentation
3. `ARCHITECTURE.md` - System design
4. `IMPLEMENTATION_SUMMARY.md` - What was built

### Enable Debugging
```csharp
// In Program.cs
builder.Services.AddLogging(logging => logging.AddConsole());
```

### Check Application Logs
- Backend: Check terminal output
- Frontend: Press F12 → Console tab

---

## Reset Everything

If everything is broken, start fresh:

```bash
# Stop all running processes (Ctrl+C)

# Clean build artifacts
cd SampleApp
rm -rf BackEnd/bin BackEnd/obj
rm -rf FrontEnd/bin FrontEnd/obj
rm -rf BackEnd/ecommerce.db

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run --project BackEnd/BackEnd.csproj
# In another terminal:
dotnet run --project FrontEnd/FrontEnd.csproj
```

---

**Still having issues? Check the error message carefully and search the documentation files! 🔍**
