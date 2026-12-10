using AzureLearningAPI;
using AzureLearningAPI.Interface;
using AzureLearningAPI.Service;
using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using System;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// Get Key Vault URL (expecting something like: https://{vault-name}.vault.azure.net/)
var keyVaultUrl = builder.Configuration["KeyVault:VaultUrl"];

// Add Key Vault as configuration source when a Vault URL is provided
if (!string.IsNullOrEmpty(keyVaultUrl))
{
    try
    {
        builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUrl), new DefaultAzureCredential());
    }
    catch (Exception)
    {
        // If Key Vault isn't reachable or DefaultAzureCredential isn't configured in the environment,
        // fallback to appsettings values. Avoid throwing during startup.
    }
}

builder.Services.AddApplicationInsightsTelemetry();

builder.Services.AddScoped<ServiceBusSenderService>();
builder.Services.AddScoped<IBlobService, BlobService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
