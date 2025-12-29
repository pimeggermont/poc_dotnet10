// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Npgsql;
using PocDotnet10;
using PocDotnet10.Models;

Console.WriteLine("Entity Framework Core POC");
JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
{
    TypeNameHandling = TypeNameHandling.All,
    MetadataPropertyHandling = MetadataPropertyHandling.ReadAhead
};

// Create DbContext options
var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
var dataSourceBuilder = new NpgsqlDataSourceBuilder("Server=localhost;Database=poc_dotnet10;UserId=postgres;Password=_password_")
    .UseJsonNet(settings: JsonSerializerSettings);
var dataSource = dataSourceBuilder.Build();
optionsBuilder.UseNpgsql(dataSource);

// Create and use the DbContext
await using var context = new ApplicationDbContext(optionsBuilder.Options);

// Ensure database is created
await context.Database.EnsureCreatedAsync();

// Create a car with immutable collections
var car = new Car
{
    Windows = ["Front", "Rear"],
    Wheels = [new Wheel { Size = 1 }, new Wheel { Size = 2 }, new Wheel { Size = 3 }, new Wheel { Size = 4 }],
    Doors = [new Door { Id = 1 }, new Door { Id = 2 }],
    Stickers = ["Racing Stripes", "Flame Decal", "Speed Demon"]
};

context.Cars.Add(car);
await context.SaveChangesAsync();

Console.WriteLine("Car added successfully!");