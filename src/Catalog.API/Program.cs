using Carter;
using Marten;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddCarter();

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Database")!);
}).UseLightweightSessions();

builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173"
            // Cuando publiques Vue puedes agregar:
            // "https://tu-frontend.onrender.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Pipeline
app.UseCors("VuePolicy");

app.MapCarter();

app.Run();