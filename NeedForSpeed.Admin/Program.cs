using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NeedForSpeed.Admin.Auth;
using NeedForSpeed.Admin.Classes;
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
            // Prima il catch era vuoto: gli errori di avvio sparivano senza lasciare traccia
            Console.WriteLine(ex);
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

        // Login e registrazione utenti.
        // Va DOPO AddSmartDynamicBlazor/AddServerSideBlazor, così il nostro AuthenticationStateProvider ha la precedenza.
        builder.Services.AddScoped<CustomAuthStateProvider>();
        builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
        builder.Services.AddScoped<AuthService>();


        // Richieste di iscrizione ai campionati (invio utente, accetta/rifiuta admin)
        builder.Services.AddScoped<IscrizioniService>();

        // Policy per gestire l'accesso a tutto il portale: basta aver fatto il login.
        // Il controllo sul ruolo (Admin / Utente) è nelle singole pagine con [Authorize(Roles = "...")].
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Default_Policy", policy => policy.RequireAuthenticatedUser());
        });

        //
        // Restiìtuisco il bulder configurato
        //
        return builder;
    }
}
