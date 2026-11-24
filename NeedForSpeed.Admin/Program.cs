using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Services;

namespace NeedForSpeed.Admin;

public class Program
{
    public static async Task Main(string[] args)
    {
        string? assemblyName = typeof(Program).Assembly.GetName().Name;

        try
        {
            // Creo il builder per la BlazorApp
            WebApplicationBuilder builder = CreateWebAppBuilder(args);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStaticFiles();
            app.UseRouting();

            // Culture IT, usata principalmente dai componenti Blazorise
            var supportedCultures = new[] { "it-IT" };
            var localizationOptions = new RequestLocalizationOptions()
                .SetDefaultCulture(supportedCultures[0])
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);

            app.UseRequestLocalization(localizationOptions);

            // Authentication e Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapBlazorHub();
            // Add health check
            app.MapHealthChecks("/healthz");
            app.MapFallbackToPage("/_Host");

            // Avvio l'applicazione
            await app.RunAsync();
        }
        catch (Exception ex)
        {
        }
        finally
        {
            // Wait 5 sec to send data
            await Task.Delay(5000);
        }
    }

    public static WebApplicationBuilder CreateWebAppBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();

        // Aggiungo il controllo per lo stato dell'applicazione
        builder.Services.AddHealthChecks();

        // Inizializzo SmartDynamicBlazor
        builder.Services.AddSmartDynamicBlazor();

        // Valido le settings
        SettingsOptions settings = new();
        IConfigurationSection settingsConfiguration = builder.Configuration.GetSection(SettingsOptions.Settings);
        settingsConfiguration.Bind(settings);
        builder.Services.Configure<SettingsOptions>(settingsConfiguration);
        settings.Validate();

        // Configurazioone EF e ConnectionsStrings - MainDbContext
        builder.Services.AddDbContextFactory<MainDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
            .EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine));

        // Gruppo necessario per essere autorizzati all'accesso.
        // La settins settings.Gruppo_Accesso_Portale può contentere un "GruppoAD" o un "Gruppo Applicativo" del SAC.
        string? gruppoAccesso = settings.Gruppo_Accesso_Portale;

        // Policy per gestire l'accesso a tutto il portale
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Default_Policy", policy => policy.RequireAssertion((context) =>
            {
                if (string.IsNullOrEmpty(gruppoAccesso))
                    return false;

                // "*" --> Abilita solamente gli utenti autenticati
                if (gruppoAccesso == "*")
                    return context.User.Identity?.IsAuthenticated ?? false;

                // Controllo prima un eventuale GruppoApplicativo
                if (context.User.IsInRole(gruppoAccesso))
                    return true;

                // Se non sono ancora autenticato provo tramite GruppoAD.
                // nel caso di gruppo AD, provo a transformare il nome del gruppo in un ID, ovvero SID del gruppo.
                string sIDGroup = SmartDynamicBlazor.Classes.Utility.GetSidObjectDomain(gruppoAccesso);
                return context.User.IsInRole(sIDGroup);
            }));
        });

        //
        // Restiìtuisco il bulder configurato
        //
        return builder;
    }
}