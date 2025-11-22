using ExpenseManager.Application.Service.Maintenance;
using ExpenseManager.Application.Service.Movement;
using ExpenseManager.Application.Service.Reports;
using ExpenseManager.Domain.Interfaces.Maintenance;
using ExpenseManager.Domain.Interfaces.Movement;
using ExpenseManager.Infrastructure.Data;
using ExpenseManager.Infrastructure.Repository.Maintenance;
using ExpenseManager.Infrastructure.Repository.Movement;
using ExpenseManagerAPI.Configuration;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure DbContext
builder.Services.AddDbContext<ExpenseManagerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(500)
    )
);

// Register Repositories
builder.Services.AddScoped<IExpenseTypeRepository, ExpenseTypeRepository>();
builder.Services.AddScoped<IMonetaryFundRepository, MonetaryFundRepository>();
builder.Services.AddScoped<IExpenseHeaderRepository, ExpenseHeaderRepository>();
builder.Services.AddScoped<IDepositRepository, DepositRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

// Register Services
builder.Services.AddScoped<ExpenseTypeService>();
builder.Services.AddScoped<MonetaryFundService>();
builder.Services.AddScoped<ExpenseHeaderService>();
builder.Services.AddScoped<DepositService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<MovementReportService>();

// Configure OData
builder.Services.AddODataSupport();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
