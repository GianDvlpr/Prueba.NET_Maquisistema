using FluentValidation;
using Maquisistema.Products.Api.Middlewares;
using Maquisistema.Products.Application.Contracts;
using Maquisistema.Products.Infrastructure.Caching;
using Maquisistema.Products.Infrastructure.Persistence;
using Maquisistema.Products.Infrastructure.Repositories;
using Maquisistema.Products.Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Maquisistema.Products.Application.Features.Products.Commands.CreateProductCommand).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(Maquisistema.Products.Application.Features.Products.Commands.CreateProductCommandValidator).Assembly);

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddHttpClient<IDiscountService, DiscountService>();
builder.Services.AddScoped<IProductStatusCacheService, ProductStatusCacheService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();