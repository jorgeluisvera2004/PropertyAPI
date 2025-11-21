using MongoDB.Driver;
using PropertyAPI.Configuration;
using PropertyAPI.Repositories;
using PropertyAPI.Services;

var builder = WebApplication.CreateBuilder(args);


// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteDevServer", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",    // Vite dev server por defecto
                "https://localhost:5173",   // Vite con HTTPS
                "http://127.0.0.1:5173",    // Alternativa localhost
                "https://127.0.0.1:5173")   // Alternativa con HTTPS
              .AllowAnyHeader()
              .AllowAnyMethod(); 
    });
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// Configuration - Registrar MongoDBSettings como servicio
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDB"));

// Registrar MongoDBSettings como instancia singleton para inyección directa
builder.Services.AddSingleton<MongoDBSettings>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var settings = new MongoDBSettings();
    configuration.GetSection("MongoDB").Bind(settings);
    return settings;
});

// MongoDB Client
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<MongoDBSettings>();
    return new MongoClient(settings.ConnectionString);
});

// MongoDB Database
builder.Services.AddScoped<IMongoDatabase>(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IMongoClient>();
    var settings = serviceProvider.GetRequiredService<MongoDBSettings>();
    return client.GetDatabase(settings.DatabaseName);
});

// Repositories
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();
builder.Services.AddScoped<IPropertyImageRepository, PropertyImageRepository>(); 
builder.Services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();

// Services
builder.Services.AddScoped<IPropertyService, PropertyService>();

var app = builder.Build();

// Configure the HTTP request pipeline
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseCors("AllowViteDevServer");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }