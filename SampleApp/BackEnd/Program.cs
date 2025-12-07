using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using BackEnd.Data;
using BackEnd.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ecommerce.db"));

builder.Services.AddOpenApi(options =>
{
    // current workaround for port forwarding in codespaces
    // https://github.com/dotnet/aspnetcore/issues/57332
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Servers = [];
        return Task.CompletedTask;
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply migrations and create database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Products API
app.MapGet("/api/products", async (AppDbContext db) =>
    await db.Products.ToListAsync())
.WithName("GetProducts");

app.MapGet("/api/products/{id}", async (int id, AppDbContext db) =>
    await db.Products.FindAsync(id) is Product product
        ? Results.Ok(product)
        : Results.NotFound())
.WithName("GetProductById");
// Orders API
app.MapGet("/api/orders", async (AppDbContext db) =>
    await db.Orders.Include(o => o.Items).ThenInclude(oi => oi.Product).ToListAsync())
.WithName("GetOrders");
app.MapGet("/api/orders/{id}", async (int id, AppDbContext db) =>
    await db.Orders.Include(o => o.Items).ThenInclude(oi => oi.Product)
        .FirstOrDefaultAsync(o => o.Id == id) is Order order
        ? Results.Ok(order)
        : Results.NotFound())
.WithName("GetOrderById");
app.MapPost("/api/orders", async (Order order, AppDbContext db) =>
{
    db.Orders.Add(order);
    await db.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.Id}", order);
})
.WithName("CreateOrder");
app.MapPut("/api/products/{id}/stock", async (int id, int quantity, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null)
        return Results.NotFound();

    product.Stock = quantity;
    await db.SaveChangesAsync();
    return Results.Ok(product);
})
.WithName("UpdateProductStock");
