using AIPractise_exercise.Data;
using AIPractise_exercise.Plugins;
using AIPractise_exercise.Repositories;
using AIPractise_exercise.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Google.GenAI;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EmployeeDB")));
// Repository
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// Employee Plugin
builder.Services.AddScoped<EmployeePlugin>();

// Gemini API
var geminiApiKey =
    builder.Configuration["Gemini:ApiKey"]
    ?? throw new InvalidOperationException(
        "Gemini API key is missing.");
// Gemini via Google's official .NET SDK (Google.GenAI), exposed as an IChatClient.
// Semantic Kernel uses this IChatClient and handles calling the Employee plugin functions.
builder.Services.AddSingleton(new Client(apiKey: geminiApiKey));
builder.Services.AddChatClient(sp =>
        sp.GetRequiredService<Client>().AsIChatClient("gemini-3.5-flash-lite"),
        ServiceLifetime.Scoped) // scoped, so plugin functions can use the per-request Kernel/DbContext
    .UseFunctionInvocation(); // runs the plugin functions Gemini asks for, then sends results back
builder.Services.AddScoped<Kernel>(serviceProvider =>
{
    var kernel = new Kernel(serviceProvider);

    var employeePlugin =
        serviceProvider.GetRequiredService<EmployeePlugin>();

    kernel.Plugins.AddFromObject(
        employeePlugin,
        "Employee");

    return kernel;
});

builder.Services.AddScoped<EmployeeAIService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
