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

        [Display(Name = "Scuderia", Order = 3)]
        [Filter(Name = "Scuderia", Order = 3, FilterCondition = FilterConditions.Equal)]
        [DropDownList(typeof(Scuderie), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeScuderia { get; set; }

        [Display(Name = "Esperienza totale", Order = 4)]
        [Filter(Name = "Esperienza totale", Order = 4, DontApplyFilterOnQuery = true)]
        public int Esperienza { get; set; }

        [Display(Name = "Vittorie gare", Order = 5)]
        [Filter(Name = "Vittorie gare", Order = 5, DontApplyFilterOnQuery = true)]
        public int VittorieGare { get; set; }

        [Display(Name = "Vittorie campionati", Order = 6)]
        [Filter(Name = "Vittorie campionati", Order = 6, DontApplyFilterOnQuery = true)]
        public int VittorieCampionati { get; set; }
    }
}
