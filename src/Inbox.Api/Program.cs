using Inbox.Api.Data;
using Inbox.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<InboxDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("InboxDatabase"))
);

builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<CaseService>();
builder.Services.AddScoped<AssignmentService>();

var app = builder.Build();

// Unbehandelte Ausnahmen und leere Fehlerantworten (z. B. 404 für unbekannte Pfade)
// werden ebenfalls als ProblemDetails ausgeliefert, ohne interne Details preiszugeben.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
