using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.AutomobiliPage
{
    /// <summary>
    /// <see cref="MacchineLista"/>
    /// </summary>
    public class AutomobiliUsersListaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 3)]
        [Filter(Name = "Tipo", Order = 3, FilterCondition = FilterConditions.Contains)]
        public string Tipo { get; set; }

        [Display(Name = "Velocita", Order = 4)]
        [Filter(Name = "Velocita", Order = 4, FilterCondition = FilterConditions.Contains)]
        public double Velocita { get; set; }

        [Display(Name = "ConsumoCarburante", Order = 5)]
        [Filter(Name = "ConsumoCarburante", Order = 5, FilterCondition = FilterConditions.Contains)]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "ModalitaNitro", Order = 6)]
        [Filter(Name = "ModalitaNitro", Order = 6, FilterCondition = FilterConditions.Contains)]
        public int ModalitaNitro { get; set; }

        [Display(Name = "VelocitaNitro", Order = 7)]
        [Filter(Name = "VelocitaNitro", Order = 7, FilterCondition = FilterConditions.Contains)]
        public double VelocitaNitro { get; set; }

        [Display(Name = "ConsumoNitro", Order = 8)]
        [Filter(Name = "ConsumoNitro", Order = 8, FilterCondition = FilterConditions.Contains)]
        public double ConsumoNitro { get; set; }
    }

    /// <summary>
    /// Dettaglio in SOLA LETTURA (lato utente). <see cref="Macchine"/>
    /// </summary>
    public class AutomobiliDettaglioMetaData
    {
        // L'Id non viene mostrato
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [ReadOnly(true)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 2)]
        [ReadOnly(true)]
        public string Tipo { get; set; }

        [Display(Name = "Pilota", Order = 3)]
        [ReadOnly(true)]
        [DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = false, OrderByCondition = "Nome ASC")]
        public Guid IdPilota { get; set; }

        [Display(Name = "Nome colore", Order = 4)]
        [ReadOnly(true)]
        public string ColorName { get; set; }

        [Display(Name = "Valore colore", Order = 5)]
        [ReadOnly(true)]
        public string ColorValue { get; set; }

        [Display(Name = "Velocità", Order = 6)]
        [ReadOnly(true)]
        public double Velocita { get; set; }

        [Display(Name = "Salute max gomme", Order = 7)]
        [ReadOnly(true)]
        public double SaluteMaxGomme { get; set; }

        [Display(Name = "Tempo ricarica gomme", Order = 8)]
        [ReadOnly(true)]
        public double TempoRicaricaGomme { get; set; }

        [Display(Name = "Consumo gomme", Order = 9)]
        [ReadOnly(true)]
        public double ConsumoGomme { get; set; }

        [Display(Name = "Carburante max", Order = 10)]
        [ReadOnly(true)]
        public double CarburanteMax { get; set; }

        [Display(Name = "Consumo carburante", Order = 11)]
        [ReadOnly(true)]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "Tempo ricarica carburante", Order = 12)]
        [ReadOnly(true)]
        public double TempoRicaricaCarburante { get; set; }

        [Display(Name = "Modalità nitro", Order = 13)]
        [ReadOnly(true)]
        public int ModalitaNitro { get; set; }

        [Display(Name = "Velocità nitro", Order = 14)]
        [ReadOnly(true)]
        public double VelocitaNitro { get; set; }

        [Display(Name = "Consumo nitro", Order = 15)]
        [ReadOnly(true)]
        public double ConsumoNitro { get; set; }
    }
}
