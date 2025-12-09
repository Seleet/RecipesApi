using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// 1. Controllers (Web API)
// -----------------------------
//builder.Services.AddControllers();




builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);


// -----------------------------
// 2. Connection string
// -----------------------------
var connString =
    "Data Source=DESKTOP-HQMAQAF\\SQLEXPRESS;Initial Catalog=RecipesDb;Integrated Security=SSPI;TrustServerCertificate=True;";

// -----------------------------
// 3. EF Core DbContext
// -----------------------------
builder.Services.AddDbContext<RecipesDbContext>(options =>
    options.UseSqlServer(connString));

// -----------------------------
// 4. Swagger (API documentation)
// -----------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -----------------------------
// 5. Swagger i Development
// -----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// -----------------------------
// 6. Middleware
// -----------------------------
app.UseHttpsRedirection();
app.UseAuthorization();

// -----------------------------
// 7. Routing
// -----------------------------
app.MapControllers();

// -----------------------------
// 8. Run application
// -----------------------------
app.Run();
