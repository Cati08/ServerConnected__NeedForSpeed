using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.PilotiPage
{
    /// <summary>
    /// <see cref="PilotiLista"/>
    /// </summary>
    public class PilotiListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]

        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Cognome", Order = 3)]
        [Filter(Name = "Cognome", Order = 3, FilterCondition = FilterConditions.Contains)]
        public string Cognome { get; set; }

        [Display(Name = "Esperienza Totale", Order = 4)]
        [Filter(Name = "Esperienza Totale", Order = 4, DontApplyFilterOnQuery = true)]
        public int Esperienza { get; set; }

        [Display(Name = "Scuderia", Order = 5)]
        [Filter(Name = "Scuderia", Order = 5, FilterCondition = FilterConditions.Equal)]
        [DropDownList(typeof(Scuderie), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeScuderia { get; set; }

        [Display(Name = "Vittorie gare", Order = 6)]
        [Filter(Name = "Vittorie gare", Order = 6, DontApplyFilterOnQuery = true)]
        public int VittorieGare { get; set; }

        [Display(Name = "Vittorie campionati", Order = 7)]
        [Filter(Name = "Vittorie campionati", Order = 7, DontApplyFilterOnQuery = true)]
        public int VittorieCampionati { get; set; }
    }

    /// <summary>
    /// <see cref="Piloti"/>
    /// </summary>
    public class PilotiDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Required(ErrorMessage = "Il nome è obbligatorio")]
        public string Nome { get; set; }

        [Display(Name = "Cognome", Order = 3)]
        [Required(ErrorMessage = "Il cognome è obbligatorio")]
        public string Cognome { get; set; }

        [Display(Name = "Esperienza Totale", Order = 4)]
        [Required]
        [RegularExpression(@"^\d+$", ErrorMessage = "L'esperienza deve essere un numero intero maggiore o uguale a 0.")]
        public int Esperienza { get; set; }

        // Le scuderie vengono dalla tabella Scuderie (il valore salvato è il nome)
        [Display(Name = "Scuderia", Order = 5)]
        [Required(ErrorMessage = "La scuderia è obbligatoria")]
        [DropDownList(typeof(Scuderie), "Nome", null, new[] { "Nome" }, AllowNullValue = false)]
        public string NomeScuderia { get; set; }

        // Solo lettura: le aggiorna la simulazione quando il pilota vince
        [Display(Name = "Vittorie gare", Order = 6)]
        [ReadOnly(true)]
        public int VittorieGare { get; set; }

        [Display(Name = "Vittorie campionati", Order = 7)]
        [ReadOnly(true)]
        public int VittorieCampionati { get; set; }
    }


}
