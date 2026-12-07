using System.Reflection;
using EEMS.Expense.API.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseApplicationExceptionHandling();
app.UseHttpsRedirection();

// migration apply ve seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ExpenseDbContext>();
    await dbContext.Database.MigrateAsync();

    await Seeder.Seed(dbContext);
}

// register agent endpoint
RegisterRoutes.MapRoutes(app, Assembly.GetAssembly(typeof(EEMS.Expense.Application.Interfaces.IEndpoint)));

app.Run();
