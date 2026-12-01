using System.ComponentModel.DataAnnotations.Schema;

namespace NeedForSpeed.Admin.Models
{
    /// <summary>
    /// Estensione di <see cref="ScuderieLista"/> (entità della SmartList): proprietà solo di
    /// presentazione, NON mappate sul database, usate dalla riga espandibile con piloti e macchine.
    /// </summary>
    public partial class ScuderieLista
    {
        /// <summary>true quando la riga espansa è aperta.</summary>
        [NotMapped]
        public bool ShowMoreInfo { get; set; }

        /// <summary>Piloti della scuderia, caricati in modo asincrono alla prima apertura della riga.</summary>
        [NotMapped]
        public List<PilotiScuderie>? PilotiList { get; set; }

        /// <summary>Macchine della scuderia, caricate in modo asincrono alla prima apertura della riga.</summary>
        [NotMapped]
        public List<MacchineScuderie>? MacchineList { get; set; }
    }
}
