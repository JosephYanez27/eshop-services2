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
    opts.Connection(
        builder.Configuration.GetConnectionString("Database")!
    );
})
.UseLightweightSessions();


// Health Check
builder.Services.AddHealthChecks();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build();


// Pipeline

app.UseCors("VuePolicy");


app.MapCarter();


// Health endpoint
app.MapHealthChecks("/health");


app.Run();