using NeedForSpeed.Admin.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeedForSpeed.Admin.Models
{
    /// <summary>
    /// Estensione di <see cref="CampionatiLista"/> (entità della SmartList): proprietà solo di
    /// presentazione, NON mappate sul database, usate dalla riga espandibile con le piste.
    /// </summary>
    public partial class CampionatiLista
    {
        /// <summary>true quando la riga espansa è aperta.</summary>
        [NotMapped]
        public bool ShowMoreInfo { get; set; }

        /// <summary>Piste del campionato, caricate in modo asincrono alla prima apertura della riga.</summary>
        [NotMapped]
        public List<CampionatiPiste>? PisteList { get; set; }
    
        

    }

}


