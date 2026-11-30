using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.PilotiUserPage
{
    /// <summary>
    /// Lista piloti lato utente (sola lettura) - entità <see cref="PilotiLista"/>:
    /// una riga per pilota con nome, cognome ed esperienza totale;
    /// l'esperienza per pista è nella riga espandibile della lista.
    /// </summary>
    public class PilotiUserMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Cognome", Order = 2)]
        [Filter(Name = "Cognome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Cognome { get; set; }

        [Display(Name = "Esperienza totale", AutoGenerateFilter = false, Order = 3)]
        public int Esperienza { get; set; }
    }
}
