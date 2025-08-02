
using AppRinha._2___Application.DTOs.Request;
using AppRinha._2___Application.Handlers;
using AppRinha._2___Application.Interfaces.Repositories;
using AppRinha._2___Application.Interfaces.Services;
using AppRinha._2___Application.Services;
using AppRinha._3___Domain.Enums;
using AppRinha._4___Infrastructure.Messaging;
using AppRinha._4___Infrastructure.Repositories;
using AppRinha._4___Infrastructure.Workers;
using AppRinha._5___CrossCutting.Settings;
using Npgsql;
using System.Data;

namespace AppRinha
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(80);
            });

            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(5);
                serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(5);
                serverOptions.Limits.MaxConcurrentConnections = 100_000;
                serverOptions.Limits.MaxConcurrentUpgradedConnections = 100_000;
                serverOptions.AddServerHeader = false;
            });

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHttpClient<IHttpRequestService, HttpRequestService>();

            builder.Services.Configure<PaymentProcessorSettings>(builder.Configuration.GetSection("PaymentProcessor"));

            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();

            builder.Services.AddSingleton<ChannelQueue<PaymentRequest>>();

            builder.Services.AddScoped<IDbConnection>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var connectionString = configuration.GetConnectionString("Default");
                return new NpgsqlConnection(connectionString);
            });

            builder.Services.AddHostedService<Worker>();

            Dapper.SqlMapper.AddTypeHandler(new EnumAsStringHandler<ProviderEnum>());

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
