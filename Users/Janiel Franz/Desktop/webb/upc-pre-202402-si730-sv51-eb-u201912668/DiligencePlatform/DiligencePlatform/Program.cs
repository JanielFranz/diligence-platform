using ACME.LearningCenterPlatform.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using DiligencePlatform.IAM.Application.Internal.CommandServices;
using DiligencePlatform.IAM.Application.Internal.OutboundServices;
using DiligencePlatform.IAM.Application.Internal.QueryServices;
using DiligencePlatform.IAM.Domain.Model.Commands;
using DiligencePlatform.IAM.Domain.Model.Queries;
using DiligencePlatform.IAM.Domain.Repositories;
using DiligencePlatform.IAM.Domain.Services;
using DiligencePlatform.IAM.Infrastructure.Hashing.BCrypt.Services;
using DiligencePlatform.IAM.Infrastructure.Persistence.EFC.Repositories;
using DiligencePlatform.IAM.Infrastructure.Pipeline.Middleware.Extensions;
using DiligencePlatform.IAM.Infrastructure.Tokens.JWT.Configuration;
using DiligencePlatform.IAM.Infrastructure.Tokens.JWT.Services;
using DiligencePlatform.Shared.Domain.Repositories;
using DiligencePlatform.Shared.Infrastructure.Persistence.Configuration;
using DiligencePlatform.Shared.Infrastructure.Persistence.Repositories;
using DiligencePlatform.Shared.Infrastructure.Pipeline.Middleware.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (connectionString == null)
{
    throw new InvalidOperationException("Connection string not found.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlServer(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    }
    else if (builder.Environment.IsProduction())
    {
        options.UseSqlServer(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Error);
    }
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
    options.AddPolicy(
        "AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()));

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// IAM Bounded Context Dependency Injection Configuration
// TokenSettings Configuration
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IHashingService, HashingService>();


// Common Exception Handling Middleware
builder.Services.AddExceptionHandler<CommonExceptionHandler>();
builder.Services.AddExceptionHandler<CommonExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    
    var userCommandService = services.GetRequiredService<IUserCommandService>();
    var userQueryService = services.GetRequiredService<IUserQueryService>();

    
    var users = await userQueryService.Handle(new GetAllUsersQuery());
    if (!users.Any())
    {
        // Crear usuario por defecto usando el command service
        var seedUserCommand = new SeedUserCommand();
        await userCommandService.Handle(seedUserCommand);
    }


    
}

app.UseCors("AllowAllPolicy");

// Enable Request Authorization Middleware
app.UseRequestAuthorization();

// Enable Exception Handling Middleware
app.UseExceptionHandler();

// Other Middleware
app.UseHttpsRedirection();
app.UseAuthorization();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();