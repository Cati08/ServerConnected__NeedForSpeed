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

        [Display(Name = "Nome", Order = 1 + 4)]
        [Filter(Name = "Nome", Order = 1 + 4, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }
        
        [Display(Name = "Scuderia", Order = 2 + 4)]
        [Filter(Name = "Scuderia", Order = 2 + 4, FilterCondition = FilterConditions.Equal)]
        [DropDownList(typeof(Scuderie), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeScuderia { get; set; }

        [Display(Name = "Tipo", Order = 3 + 4)]
        [Filter(Name = "Tipo", Order = 3 + 4, FilterCondition = FilterConditions.Contains)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair("Supercar", "Supercar")]
        [KeyValuePair("Sportiva", "Sportiva")]
        [KeyValuePair("Rally", "Rally")]
        [KeyValuePair("Hypercar", "Hypercar")]
        [KeyValuePair("Casual", "Casual")]
        public string Tipo { get; set; }

        [Display(Name = "Pilota", AutoGenerateFilter = false, Order = 4 + 4)]
        public string NominativoPilota { get; set; }

        [Display(Name = "Pilota", AutoGenerateField = false, Order = 4 + 4)]
        [Filter(Name = "Pilota", Order = 4 + 4)]
        [DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = true)]
        public Guid IdPilota { get; set; }

        [Display(Name = "Velocita", AutoGenerateFilter = false, Order = 5 + 4)]
        public double Velocita { get; set; }

        [Display(Name = "ConsumoCarburante", AutoGenerateFilter = false, Order = 6 + 4)]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "ModalitaNitro", Order = 7 + 4)]
        [Filter(Name = "ModalitaNitro", Order = 7 + 4)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair(Key = "1", Value = "1 - Primo giro")]
        [KeyValuePair(Key = "2", Value = "2 - Momento casuale o vicino al traguardo")]
        [KeyValuePair(Key = "3", Value = "3 - Carburante quasi finito")]
        [KeyValuePair(Key = "4", Value = "4 - all'ultimo momento utile")]
        public int ModalitaNitro { get; set; }

        [Display(Name = "VelocitaNitro", AutoGenerateFilter = false, Order = 8 + 4)]
        public double VelocitaNitro { get; set; }

        [Display(Name = "ConsumoNitro", AutoGenerateFilter = false, Order = 9 + 4)]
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

        [Display(Name = "Nome", Order = 1 + 4)]
        [ReadOnly(true)]
        public string Nome { get; set; }

        [Display(Name = "Scuderia", Order = 2 + 4)]
        [ReadOnly(true)]
        public string NomeScuderia { get; set; }

        [Display(Name = "Tipo", Order = 3 + 4)]
        [ReadOnly(true)]
        public string Tipo { get; set; }

        [Display(Name = "Pilota", Order = 4 + 4)]
        [ReadOnly(true)]
        [DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = false, OrderByCondition = "Nome ASC")]
        public Guid IdPilota { get; set; }

        [Display(Name = "Velocità", Order = 6 + 4)]
        [ReadOnly(true)]
        public double Velocita { get; set; }

        [Display(Name = "Salute max gomme", Order = 7 + 4)]
        [ReadOnly(true)]
        public double SaluteMaxGomme { get; set; }

        [Display(Name = "Tempo ricarica gomme", Order = 8 + 4)]
        [ReadOnly(true)]
        public double TempoRicaricaGomme { get; set; }

        [Display(Name = "Consumo gomme", Order = 9 + 4)]
        [ReadOnly(true)]
        public double ConsumoGomme { get; set; }

        [Display(Name = "Carburante max", Order = 10 + 4)]
        [ReadOnly(true)]
        public double CarburanteMax { get; set; }

        [Display(Name = "Consumo carburante", Order = 11 + 4)]
        [ReadOnly(true)]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "Tempo ricarica carburante", Order = 12 + 4)]
        [ReadOnly(true)]
        public double TempoRicaricaCarburante { get; set; }

        [Display(Name = "Modalità nitro", Order = 13 + 4)]
        [ReadOnly(true)]
        public int ModalitaNitro { get; set; }

        [Display(Name = "Velocità nitro", Order = 14 + 4)]
        [ReadOnly(true)]
        public double VelocitaNitro { get; set; }

        [Display(Name = "Consumo nitro", Order = 15 + 4)]
        [ReadOnly(true)]
        public double ConsumoNitro { get; set; }
    }
}
