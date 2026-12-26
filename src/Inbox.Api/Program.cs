using Inbox.Api.Data;
using Inbox.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<InboxDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("InboxDatabase"))
);

builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<CaseService>();
builder.Services.AddScoped<AssignmentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
