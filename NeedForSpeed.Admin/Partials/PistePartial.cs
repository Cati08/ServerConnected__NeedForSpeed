using System.ComponentModel.DataAnnotations.Schema;

namespace NeedForSpeed.Admin.Models;

/// <summary>
/// Estensione di <see cref="Piste"/> (entità del database): proprietà solo di presentazione,
/// NON mappata sul database, usata dalla RelationalModal del dettaglio piloti lato utente.
/// </summary>
public partial class Piste
{
    /// <summary>Esperienza del pilota mostrato sulla pista (valorizzata da PilotiUser_dettaglio, non è una colonna di Piste).</summary>
    [NotMapped]
    public int EsperienzaPilota { get; set; }
}
