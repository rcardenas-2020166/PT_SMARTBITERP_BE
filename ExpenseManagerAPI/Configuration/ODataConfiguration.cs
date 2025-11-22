using ExpenseManager.Application.DTO.Maintenance;
using ExpenseManager.Application.DTO.Movement;
using ExpenseManager.Application.DTO.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;
using Newtonsoft.Json.Serialization;

namespace ExpenseManagerAPI.Configuration
{
    public static class ODataConfiguration
    {
        public static IMvcBuilder AddODataSupport(this IServiceCollection service)
        {
            var builder = new ODataConventionModelBuilder();

            var expenseTypeEntitySet = builder.EntitySet<ExpenseTypeDto>("ExpenseType");
            expenseTypeEntitySet.EntityType.HasKey(e => e.ExpenseTypeId);

            var monetaryFundEntitySet = builder.EntitySet<MonetaryFundDto>("MonetaryFund");
            monetaryFundEntitySet.EntityType.HasKey(m => m.MonetaryFundId);

            var expenseHeaderEntitySet = builder.EntitySet<ExpenseHeaderDto>("ExpenseHeader");
            expenseHeaderEntitySet.EntityType.HasKey(e => e.ExpenseHeaderId);

            var depositEntitySet = builder.EntitySet<DepositDto>("Deposit");
            depositEntitySet.EntityType.HasKey(d => d.DepositId);

            var budgetEntitySet = builder.EntitySet<BudgetDto>("Budget");
            budgetEntitySet.EntityType.HasKey(b => b.BudgetId);

            var movementReportEntitySet = builder.EntitySet<MovementReportDto>("Report");
            movementReportEntitySet.EntityType.HasKey(m => m.Id);

            return service.AddControllers()
                .AddOData(opt => 
                {
                    opt.Select().Filter().OrderBy().Expand().Count().SetMaxTop(100)
                        .AddRouteComponents("odata", builder.GetEdmModel());
                })
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                });
        }
    }
}

