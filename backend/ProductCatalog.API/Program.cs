using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Common.Behaviors;
using ProductCatalog.Application.Common.Interfaces;
using ProductCatalog.Application.Products.Commands.CreateProduct;
using ProductCatalog.Infrastructure.Persistence;
using ProductCatalog.Infrastructure.Services;
using System.Reflection;
using FluentValidation;
using MediatR;
using Polly;
using Polly.Extensions.Http;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Product Catalog API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("ProductCatalogDb"));

builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly);
});

builder.Services.AddValidatorsFromAssembly(typeof(CreateProductCommandValidator).Assembly);

builder.Services.AddHttpClient("ProductService");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    SeedData(context);
}

app.Run();

static void SeedData(ApplicationDbContext context)
{
    if (!context.Products.Any())
    {
        var products = new[]
        {
            new ProductCatalog.Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                Name = "Notebook Dell Inspiron 15",
                Description = "Notebook para trabalho e estudos",
                Price = 2500.00m,
                Stock = 5,
                Category = "Informática",
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                IsActive = true
            },
            new ProductCatalog.Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                Name = "Smartphone Samsung Galaxy A54",
                Description = "Smartphone intermediário com boa câmera",
                Price = 1200.00m,
                Stock = 8,
                Category = "Celulares",
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                IsActive = true
            },
            new ProductCatalog.Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                Name = "Cadeira de Escritório",
                Description = "Cadeira ergonômica para home office",
                Price = 450.00m,
                Stock = 15,
                Category = "Móveis",
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-3),
                IsActive = true
            },
            new ProductCatalog.Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                Name = "Monitor LG 24\"",
                Description = "Monitor Full HD para escritório",
                Price = 800.00m,
                Stock = 3,
                Category = "Informática",
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                IsActive = true
            },
            new ProductCatalog.Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                Name = "Mouse Logitech",
                Description = "Mouse sem fio para computador",
                Price = 80.00m,
                Stock = 25,
                Category = "Acessórios",
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
                IsActive = true
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
