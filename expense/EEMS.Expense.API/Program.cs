using System.Reflection;
using System.Text;
using EEMS.Expense.API.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using EEMS.Expense.API.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());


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

builder.Services.AddInternalApiKey(builder.Configuration[ApiKeyDefaults.ConfigurationKey]);

builder.Services.AddHostedService<DomainEventPullingPublisher>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.UseApplicationExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseInternalApiKeyGuard();

// migration apply ve seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ExpenseDbContext>();
    await dbContext.Database.MigrateAsync();

    await Seeder.Seed(dbContext);
}

// register agent endpoint
RegisterRoutes.MapRoutes(app, Assembly.GetAssembly(typeof(ApplicationServiceRegistration)));

app.Run();
