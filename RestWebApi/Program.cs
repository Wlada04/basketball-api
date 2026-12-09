using Application.Arenas.Commands;
using Infrastructure;
using RestWebApi.ExceptionHandeling;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Domain;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<BasketballContext>();
builder.Services.AddMediatR(conf => conf.RegisterServicesFromAssembly(typeof(CreateArenaCommand).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(CreateArenaCommand).Assembly);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddIdentityCore<User>(options =>
{
    options.User.RequireUniqueEmail = true;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<BasketballContext>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false,
            RequireExpirationTime = false,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("dasoici9df931021nkmnsdsapdpas21aspadssd2112i34kg"))
        };
    });
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

var app = builder.Build();

using(var scope = app.Services.CreateScope()){
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var context = scope.ServiceProvider.GetRequiredService<BasketballContext>();

    if (!await roleManager.RoleExistsAsync("Reader"))
    {
        var result = await roleManager.CreateAsync(new IdentityRole("Reader"));
        if (!result.Succeeded)
            throw new InvalidOperationException("Failed to create Reader role.");
    }


    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        var result = await roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!result.Succeeded)
            throw new InvalidOperationException("Failed to create Admin role.");
    }


    var admins = await userManager.GetUsersInRoleAsync("Admin");

    if (!admins.Any())
    {
        User baseAdmin = new User
        {
            FirstName = "Vladimir",
            LastName = "Vicentic",
            UserName = "Administrator",
            Email = "vv2004@gmail.com"
        };

        await using var transaction = await context.Database.BeginTransactionAsync();

        var result = await userManager.CreateAsync(baseAdmin, "Admin123!");
        if (!result.Succeeded)
            throw new InvalidOperationException("Failed to create admin.");

        result = await userManager.AddToRoleAsync(baseAdmin, "Admin");
        if (!result.Succeeded)
            throw new InvalidOperationException("Failed to assign admin role.");

        await transaction.CommitAsync();
    }
}



app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
