using BackEnd.Middleware;
using BackEnd.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();

// Configure the typed HttpClient for the NHTSA vPIC API
var nhtsaBaseUrl = builder.Configuration["Nhtsa:BaseUrl"] ?? "https://vpic.nhtsa.dot.gov/api/vehicles/";

builder.Services.AddHttpClient<IVehicleService, VehiclesService>(client =>
{
    client.BaseAddress = new Uri(nhtsaBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("FrontendPolicy");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
