using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.MacchineCampionatiPage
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
        public string NomeCampionato { get; set; }

        [Display(Name = "Macchina", Order = 3)]
        [Filter(Name = "Macchina", Order = 3, FilterCondition = FilterConditions.Contains)]
        public string NomeMacchina { get; set; }

        [Display(Name = "Tipo", Order = 4)]
        [Filter(Name = "Tipo", Order = 4, FilterCondition = FilterConditions.Contains)]
        public string Tipo { get; set; }

        [Display(Name = "Velocità", Order = 5)]
        public int Velocita { get; set; }

        [Display(Name = "Consumo carburante", Order = 6)]
        public decimal ConsumoCarburante { get; set; }

        [Display(Name = "Modalità nitro", Order = 7)]
        public string ModalitaNitro { get; set; }

        [Display(Name = "Velocità nitro", Order = 8)]
        public int VelocitaNitro { get; set; }

        [Display(Name = "Consumo nitro", Order = 9)]
        public decimal ConsumoNitro { get; set; }

        [Display(Name = "Data inizio", Order = 10)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime? DataInizio { get; set; }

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

        [Display(Name = "Data inizio", Order = 4)]
        public DateTime? DataInizio { get; set; }
    }
}
