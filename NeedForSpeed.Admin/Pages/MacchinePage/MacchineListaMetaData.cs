using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.Pages.MacchinePage
{

    /// <summary>
    /// <see cref="MacchineLista"/>
    /// </summary>
    public class MacchineListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 3)]
        [Filter(Name = "Tipo", Order = 3, FilterCondition = FilterConditions.Contains)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair("Supercar", "Supercar")]
        [KeyValuePair("Sportiva", "Sportiva")]
        [KeyValuePair("Rally", "Rally")]
        [KeyValuePair("Hypercar", "Hypercar")]
        [KeyValuePair("Casual", "Casual")]
        public string Tipo { get; set; }

        [Display(AutoGenerateField = false)] 
        [Filter(Name = "Pilota", Order = 4)]
        [DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = true, OrderByCondition = "Nome ASC")]
        public Guid IdPilota { get; set; }

        [Display(AutoGenerateField = false)]
        [Filter(Name = "Personalizzate da", Order = 5)]
        [DropDownList(typeof(Utenti), "Id", null, new[] { "Username" }, AllowNullValue = true, OrderByCondition = "Username ASC")]
        public Guid? IdUtente { get; set; }


        [Display(Name = "Pilota", AutoGenerateFilter = false, Order = 4)]
        public string NominativoPilota { get; set; }

        [Display(Name = "Scuderia", Order = 5)]
        [Filter(Name = "Pilota", Order = 5)]
        [DropDownList(typeof(Scuderie), "Id", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeScuderia { get; set; }


        [Display(Name = "Velocita (km/h)", AutoGenerateFilter = false, Order = 6)]
        public double Velocita { get; set; }

        [Display(Name = "ConsumoCarburante (L/h)", AutoGenerateFilter = false, Order = 7)]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "ModalitaNitro", Order = 8)]
        [Filter(Name = "ModalitaNitro", Order = 8)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair(Key = "1", Value = "1 - Primo giro")]
        [KeyValuePair(Key = "2", Value = "2 - Momento casuale o vicino al traguardo")]
        [KeyValuePair(Key = "3", Value = "3 - Carburante quasi finito")]
        [KeyValuePair(Key = "4", Value = "4 - all'ultimo momento utile")]
        public int ModalitaNitro { get; set; }

        [Display(Name = "VelocitaNitro (km/h)", AutoGenerateFilter = false, Order = 9)]
        public double VelocitaNitro { get; set; }
        
        [Display(Name = "ConsumoNitro (L/h)", AutoGenerateFilter = false, Order = 10)]
        public double ConsumoNitro { get; set; }

    }
    public class MacchineDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Required(ErrorMessage = "Il nome è obbligatorio")]
        [StringLength(30)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 3)]
        [Required(ErrorMessage = "Il tipo è obbligatorio")]
        [DropDownList(AllowNullValue = false)]
        [KeyValuePair("Supercar", "Supercar")]
        [KeyValuePair("Sportiva", "Sportiva")]
        [KeyValuePair("Rally", "Rally")]
        [KeyValuePair("Hypercar", "Hypercar")]
        [KeyValuePair("Casual", "Casual")]
        [StringLength(20)]
        public string Tipo { get; set; }

        //[Display(Name = "Pilota", Order = 4)]
        //[Required(ErrorMessage = "Il pilota è obbligatorio")]
        //[DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = false)]
        [Display(AutoGenerateField = false)]
        public Guid IdPilota { get; set; }

        //[Display(Name = "Scuderia", Order = 5)]
        //[Required(ErrorMessage = "La scuderia è obbligatoria")]
        //[DropDownList(typeof(Scuderie), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
        [Display(AutoGenerateField = false)]
        public string NomeScuderia { get; set; }


        [Display(Name = "Velocità (km/h)", Order = 7)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "La velocità deve essere maggiore di 0.")]
        public double Velocita { get; set; }

        [Display(Name = "Salute max gomme", Order = 8)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "La salute massima delle gomme deve essere maggiore di 0.")]
        public double SaluteMaxGomme { get; set; }

        [Display(Name = "Tempo ricarica gomme (s)", Order = 9)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "Il tempo di ricarica delle gomme deve essere maggiore di 0.")]
        public double TempoRicaricaGomme { get; set; }

        [Display(Name = "Consumo gomme", Order = 10)]
        [Required]
        [RegularExpression(@"^\d+([.,]\d+)?$", ErrorMessage = "Il consumo delle gomme non può essere negativo.")]
        public double ConsumoGomme { get; set; }

        [Display(Name = "Carburante max (L/h)", Order = 11)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "La capienza di carburante massima deve essere maggiore di 0.")]
        public double CarburanteMax { get; set; }

        [Display(Name = "Consumo carburante (L/h)", Order = 12)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "Il consumo di carburante deve essere maggiore di 0.")]
        public double ConsumoCarburante { get; set; }

        [Display(Name = "Tempo ricarica carburante (s)", Order = 13)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "Il tempo di ricarica del carburante deve essere maggiore di 0.")]
        public double TempoRicaricaCarburante { get; set; }

        [Display(Name = "Modalità nitro", Order = 14)]
        [Required(ErrorMessage = "La modalità nitro è obbligatoria")]
        // Dropdown custom: Key = valore salvato (1-4), Value = descrizione mostrata
        [DropDownList(AllowNullValue = false)]
        [KeyValuePair(Key = "1", Value = "1 - Primo giro")]
        [KeyValuePair(Key = "2", Value = "2 - Momento casuale o vicino al traguardo")]
        [KeyValuePair(Key = "3", Value = "3 - Carburante quasi finito")]
        [KeyValuePair(Key = "4", Value = "4 - all'ultimo momento utile")]
        public int ModalitaNitro { get; set; }

        [Display(Name = "Velocità nitro (km/h)", Order = 15)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "La velocità Nitro deve essere maggiore di 0.")]
        public double VelocitaNitro { get; set; }

        [Display(Name = "Consumo nitro (L/h)", Order = 16)]
        [Required]
        [RegularExpression(@"^(?!0+([.,]0*)?$)\d+([.,]\d+)?$", ErrorMessage = "Il consumo Nitro  deve essere maggiore di 0.")]
        public double ConsumoNitro { get; set; }

    }


}
