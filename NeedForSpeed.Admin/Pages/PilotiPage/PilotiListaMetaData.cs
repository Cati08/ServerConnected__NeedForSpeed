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
        [Filter(Name = "Esperienza Totale", Order = 3, DontApplyFilterOnQuery = true)]

        public int Esperienza{ get; set; }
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
    }


}
