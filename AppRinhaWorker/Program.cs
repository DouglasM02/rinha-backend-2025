using AppRinhaWorker._1___Application.Handlers;
using AppRinhaWorker._1___Application.Interfaces.Repositories;
using AppRinhaWorker._1___Application.Interfaces.Services;
using AppRinhaWorker._1___Application.Services;
using AppRinhaWorker._2___Domain.Enums;
using AppRinhaWorker._3___Infrastructure.Repositories;
using AppRinhaWorker._4___CrossCutting.Settings;
using Npgsql;
using System.Data;

namespace AppRinhaWorker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddHttpClient<IHttpRequestService, HttpRequestService>();

            builder.Services.Configure<PaymentProcessorSettings>(builder.Configuration.GetSection("PaymentProcessor"));

            builder.Services.AddScoped<IPaymentService, PaymentService>();

            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

            builder.Services.AddScoped<IDbConnection>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var connectionString = configuration.GetConnectionString("Default");
                return new NpgsqlConnection(connectionString);
            });

            Dapper.SqlMapper.AddTypeHandler(new EnumAsStringHandler<ProviderEnum>());

            builder.Services.AddHostedService<Worker>();

            var host = builder.Build();
            host.Run();
        }
    }
}