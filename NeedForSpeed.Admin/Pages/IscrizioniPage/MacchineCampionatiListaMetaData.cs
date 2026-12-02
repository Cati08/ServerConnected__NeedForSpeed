using Blazorise;
using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.IscrizioniPage
{
    /// <summary>
    /// <see cref="MacchineCampionatiLista"/>
    /// </summary>
    public class MacchineCampionatiListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 2)]
        [Filter(Name = "Campionato", Order = 2, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Campionati), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeCampionato { get; set; }

        [Display(Name = "Macchina", Order = 4)]
        [Filter(Name = "Macchina", Order = 4, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Macchine), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeMacchina { get; set; }

    }

    /// <summary>
    /// <see cref="MacchineCampionati"/>
    /// </summary>
    public class MacchineCampionatiDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 2)]
        [Required(ErrorMessage = "Il campionato è obbligatorio")]
        [DropDownList(typeof(Campionati), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
        public Guid IdCampionato { get; set; }

        [Display(Name = "Macchina", Order = 3)]
        [Required(ErrorMessage = "La macchina è obbligatoria")]
        [DropDownList(typeof(Macchine), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
        public Guid IdMacchina { get; set; }
    }
}
