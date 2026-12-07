using System.Reflection;
using EEMS.Expense.API.Routes;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using EEMS.Expense.Infrastructure.Auth;
using EEMS.Expense.API.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddOpenApi();


// Authorization Setup
var jwt = builder.Configuration.GetSection("JwtParameters").Get<JwtParameters>()!;
builder.Services.AddSingleton(jwt);
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // keep "sub" and "email" names as they are
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            RoleClaimType = "roles"
        };
    });

// every endpoint requires an authenticated user unless marked AllowAnonymous
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());


builder.Services.AddHostedService<DomainEventPullingPublisher>();
builder.Services.AddHostedService<DomainEventConsumer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseApplicationExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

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
