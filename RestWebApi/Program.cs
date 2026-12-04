using Application.Arenas.Commands;
using Infrastructure;
using RestWebApi.ExceptionHandeling;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<BasketballContext>();
builder.Services.AddMediatR(conf => conf.RegisterServicesFromAssembly(typeof(CreateArenaCommand).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(CreateArenaCommand).Assembly);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
