using Serilog;
using FluentValidation;
using System.Reflection;
using Microsoft.OpenApi.Models;
using ProvaPub.Domain.Interfaces;
using ProvaPub.Application.Common;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.Services;
using ProvaPub.Domain.Interfaces.Time;
using ProvaPub.Application.Services.Time;
using ProvaPub.Infrastructure.Repository;
using ProvaPub.Domain.Interfaces.Services;
using ProvaPub.Application.Validators.Order;
using ProvaPub.Domain.Interfaces.Services.Product;
using ProvaPub.Domain.Interfaces.Services.Customer;
using ProvaPub.Domain.Interfaces.Processor.Payments;
using ProvaPub.Domain.Interfaces.Services.OrderService;
using ProvaPub.Application.Services.Processor.Payments.Pix;
using ProvaPub.Application.Services.Processor.Payments.Paypal;
using ProvaPub.Application.Services.Processor.Payments.CreditCard;

namespace ProvaPub.Infrastructure
{
    public static class IoC
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TestDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ctx")));

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IRandomService, RandomService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICustomerService, CustomerService>();

            services.AddScoped<IOrderService, OrderService>();

            services.AddScoped<IPaymentProcessor, PixPaymentProcessor>();
            services.AddScoped<IPaymentProcessor, CreditCardPaymentProcessor>();
            services.AddScoped<IPaymentProcessor, PaypalPaymentProcessor>();

            services.AddSingleton<ILocalTimeService, LocalTimeService>();

            services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<OrderRequestValidator>();

            return services;
        }

        public static IServiceCollection AddApiDocumentation(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerGen(c =>
            {
                c.EnableAnnotations();

                c.SwaggerDoc("v1", new OpenApiInfo 
                { 
                    Title = "ProvaPub API",
                    Version = "v1"
                });

                var entryAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
                var xmlFile = $"{entryAssembly.GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            });

            return services;
        }

        public static void ConfigureSerilog(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("Logs/Log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }

        public static IApplicationBuilder UseApiDocumentation(this IApplicationBuilder app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            });
            return app;
        }

        public static WebApplication UseApiDocumentation(this WebApplication app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            });
            return app;
        }
    }
}
