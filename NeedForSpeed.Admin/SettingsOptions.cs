namespace NeedForSpeed.Admin;

public class SettingsOptions
{
    /// <summary>
    /// Nome del nodo json al quale viene bindato
    /// </summary>
    public const string Settings = "Settings";

    /// <summary>
    /// Property utilizzata per determinare il gruppo che può accedere al portale ("*" permette a tutti di accedere)
    /// default: null (nessuno può accedere)
    /// </summary>
    public string? Gruppo_Accesso_Portale { get; set; } = null;

    /// <summary>
    /// Verifica che le impostazioni siano valide
    /// </summary>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void Validate()
    {
        string errorMessage = $"{nameof(SettingsOptions)} validazione fallita, verifica le configurazioni nel nodo: {Settings}";

        if (string.IsNullOrEmpty(Gruppo_Accesso_Portale))
            throw new ArgumentNullException(nameof(Gruppo_Accesso_Portale), errorMessage);
    }
}