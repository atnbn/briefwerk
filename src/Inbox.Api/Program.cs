using Inbox.Api.Data;
using Inbox.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<Inbox.Api.Services.CaseService>();
builder.Services.AddScoped<Inbox.Api.Services.MessageService>();
builder.Services.AddScoped<AssignmentService>();
builder.Services.AddDbContext<InboxDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("InboxDatabase"));
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
