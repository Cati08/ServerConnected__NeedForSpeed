using Microsoft.AspNetCore.Components;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Classes;
using SmartDynamicBlazor.Components;
using SmartDynamicBlazor.Components.Shared;
using SmartDynamicBlazor.Services;

namespace NeedForSpeed.Admin.Pages.RisultatiPage;

/// <summary>
/// Code-behind (partial class) di MacchinePiste_Lista.razor:
/// gestisce Top e PageSize della SmartList tramite l'evento OnSearching.
/// </summary>
public partial class MacchinePiste_Lista
{
    /// <summary>Valori selezionabili nel filtro.</summary>
    private static readonly int[] TopOptions = { 100, 500, 1000, 1500 };

    /// <summary>Dimensione pagina (prima era PageSize="50" sulla SmartList).</summary>
    private const int PageSizeValue = 50;

    private MessageErrorPanel? _errorMessage;
    private SmartList<MacchinePisteLista>? _smartList;

    /// <summary>Numero massimo di record caricati dalla SmartList (default 100).</summary>
    private int Top { get; set; } = TopOptions[0];

    private async Task OnTopChanged(ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out int value) && TopOptions.Contains(value))
            Top = value;

        // Rifà la ricerca: OnSearching applicherà il nuovo Top
        if (_smartList != null)
            await _smartList.Search();
    }

    private void OnSearching(SearchingEventArgs e)
    {
        e.Top = Top;
        //e.PageSize = PageSizeValue;
    }

    private void SmartListOnError(SmartError smartError)
    {
        _ = smartError;
    }
}
