using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace NeedForSpeed.Admin.Classes;

public class CustomErrorBoundary : ErrorBoundary
{
    [Inject] public IWebHostEnvironment _hostEnvironment { get; set; }
    [Inject] public ILogger<CustomErrorBoundary> _logger { get; set; }

    protected override Task OnErrorAsync(Exception exception)
    {
        _logger.LogError(exception, "Errore non gestito, catturato da CustomErrorBoundary");

        // Se development, allora loggo gli errori in console (defaul del ErrorBoundary base)
        if (_hostEnvironment.IsDevelopment())
            return base.OnErrorAsync(exception);

        // Altrimenti non faccio nulla
        return Task.CompletedTask;
    }

    public bool ShowStackTrace => _hostEnvironment.IsDevelopment();
}