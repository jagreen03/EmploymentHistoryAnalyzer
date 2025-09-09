using System.Reflection;

using EmploymentHistory.Core;

using EmploymentHistory.RestAPI.Controllers;
using EmploymentHistory.RestAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	// Add XML comments to Swagger documentation for better API description
	var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
	var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
	c.IncludeXmlComments(xmlPath);
});

// Register your custom services for dependency injection.
// Using AddSingleton for the data service to ensure a single, consistent instance
// of the in-memory data store for the application's lifetime.
builder.Services.AddSingleton<EmploymentDataService>();
builder.Services.AddTransient<TimelineManager>(); // Use Transient for new instance per request

var app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
