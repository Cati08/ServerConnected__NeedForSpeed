using NeedForSpeed.Admin.Classes;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.Pages.RisultatiPage
{
    /// <summary>
    /// <see cref="MacchinePisteLista"/>
    /// </summary>
    //public class MacchinePisteListaMetaData
    //{
    //    [Key]
    //    [ReadOnly(true)]
    //    [Display(Name = "Id", Order = 1)]
    //    [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
    //    public Guid Id { get; set; }

    //    [Display(Name = "Campionato", Order = 2)]
    //    [Filter(Name = "Campionato", Order = 2, FilterCondition = FilterConditions.Contains)]
    //    [DropDownList(typeof(Campionati), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
    //    [Icon(Id = 0, CssClass = ConfigStatic.CssIcon_Croce)]
    //    [ReplaceValue("", 0)]
    //    public string NomeCampionato { get; set; }

    //    [Display(Name = "Pista", Order = 3)]
    //    [Filter(Name = "Pista", Order = 3, FilterCondition = FilterConditions.Contains)]
    //    [DropDownList(typeof(Piste), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
    //    public string NomePista { get; set; }

    //    [Display(Name = "Macchina", Order = 4)]
    //    [Filter(Name = "Macchina", Order = 4, FilterCondition = FilterConditions.Contains)]
    //    [DropDownList(typeof(Macchine), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
    //    public string NomeMacchina { get; set; }

    //    [Display(Name = "Tipo", Order = 5)]
    //    [Filter(Name = "Tipo", Order = 5, FilterCondition = FilterConditions.Contains)]
    //    [DropDownList(AllowNullValue = true)]
    //    [KeyValuePair("Supercar", "Supercar")]
    //    [KeyValuePair("Sportiva", "Sportiva")]
    //    [KeyValuePair("Rally", "Rally")]
    //    [KeyValuePair("Hypercar", "Hypercar")]
    //    [KeyValuePair("Casual", "Casual")]
    //    public string Tipo { get; set; }

    //    [Display(Name = "Secondi totali", AutoGenerateFilter = false, Order = 6)]
    //    public int SecondiTot { get; set; }

    //    [Display(Name = "Finita", Order = 10)]
    //    [DropDownList()]
    //    [Icon(Id = 0, CssClass = ConfigStatic.CssIcon_Spunta)]
    //    [Icon(Id = 1, CssClass = ConfigStatic.CssIcon_Croce)]
    //    [ReplaceValue("True", 0)]
    //    [ReplaceValue("False", 1)]
    //    [KeyValuePair(Key = null, Value = "Tutti")]
    //    [KeyValuePair(Key = "true", Value = "Si")]
    //    [KeyValuePair(Key = "false", Value = "No")]
    //    public bool Finita { get; set; }

    //    [Display(AutoGenerateField = false, AutoGenerateFilter = true, Order = 11)]
    //    [Filter(Name = "In Campionato")]
    //    [KeyValuePair(Key = null, Value = "Tutti")]
    //    [KeyValuePair(Key = "true", Value = "Si")]
    //    [KeyValuePair(Key = "false", Value = "No")]
    //    public bool InCampionato { get; set; }

    //    [Display(Name = "Giro di utilizzo del nitro", AutoGenerateFilter = false, Order = 12)]
    //    [Icon(Id = 0, CssClass = ConfigStatic.CssIcon_Croce)]
    //    [ReplaceValue("", 0)]
    //    public short? GiroUtilizzoNitro { get; set; }

    //    [Display(Name = "Posizione finale", Order = 13)]
    //    [Filter(Name = "Posizione finale", Order = 13)]
    //    public short posizioneFinale { get; set; }

    //    [Display(Name = "Data di Partecipazione", Order = 14)]
    //    [Filter(Name = "Data di Partecipazione", Order = 14)]
    //    [DisplayField(Format = "dd/MM/yyyy")]
    //    public DateTime DataInizio { get; set; }

    //}

    /// <summary>
    /// Log delle gare (MacchinePisteLista, una riga per gara: pista + data).
    /// Le altre colonne della vista restano nascoste: i dettagli delle macchine sono nella riga espandibile.
    /// </summary>
    public class RisultatiGareMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Pista", Order = 1)]
        [Filter(Name = "Pista", Order = 1)]
        [DropDownList(typeof(Piste), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomePista { get; set; }

        [Display(Name = "Lunghezza (m)", Order = 2)]
        [Filter(Name = "Lunghezza (m)", Order = 2, DontApplyFilterOnQuery = true)]
        public int Lunghezza_pista { get; set; }

        [Display(Name = "Tipo terreno", Order = 3)]
        [Filter(Name = "Tipo terreno", Order = 1)]
        [DropDownList(typeof(Piste), "Tipo", null, new[] { "Tipo" }, AllowNullValue = true)]
        public string TipoTerreno { get; set; }

        [Display(Name = "Data gara", Order = 4)]
        [Filter(Name = "Data gara", Order = 4)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid? IdCampionato { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public string NomeCampionato { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public string NomeMacchina { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public string Tipo { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public int SecondiTot { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public double distanza_percorsa { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public bool Finita { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public short? GiroUtilizzoNitro { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public short posizioneFinale { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public bool? InCampionato { get; set; }
    }

    /// <summary>
    /// Lista dei campionati nella pagina Risultati (riga principale: Campionato, Durata, Data inizio).
    /// <see cref="CampionatiLista"/>
    /// </summary>
    public class RisultatiCampionatiMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 1)]
        [Filter(Name = "Campionato", Order = 1, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Campionati), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]

        public string Nome { get; set; }

        [Display(Name = "Durata (giorni)", AutoGenerateFilter = false, Order = 2)]
        public int Durata { get; set; }

        [Display(Name = "Data inizio", Order = 3)]
        [Filter(Name = "Data inizio", Order = 3, FilterCondition = FilterConditions.Equal)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }
    }

//    /// <summary>
//    /// <see cref="MacchinePiste"/>
//    /// </summary>
//    public class MacchinePisteDettaglioMetaData
//    {


//        [Key]
//        [ReadOnly(true)]
//        [Display(Name = "Id", Order = 1)]
//        public Guid Id { get; set; }

//        [Display(Name = "Pista", Order = 2)]
//        [Required(ErrorMessage = "La pista è obbligatoria")]
//        [DropDownList(typeof(Piste), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
//        public Guid IdPista { get; set; }

//        [Display(Name = "Macchina", Order = 3)]
//        [Required(ErrorMessage = "La macchina è obbligatoria")]
//        [DropDownList(typeof(Macchine), "Id", null, new[] { "Nome", " (", "Tipo", ")" }, AllowNullValue = false)]
//        public Guid IdMacchina { get; set; }

//        [Display(Name = "Campionati", Order = 4)]
//        [DropDownList(typeof(Campionati), "Id", null, new[] { "Nome" }, AllowNullValue = true)]
//        public Guid? IdCampionato { get; set; }

//        [Display(Name = "Secondi totali", Order = 5)]
//        [Required]
//        [RegularExpression(@"^\d+$", ErrorMessage = "I secondi totali devono essere un numero intero non negativo.")]
//        public int SecondiTot { get; set; }

//        [Display(Name = "Giro di utilizzo del nitro", Order = 5)]
//        [Required]
//        [RegularExpression(@"^\d+$", ErrorMessage = "I secondi totali devono essere un numero intero non negativo.")]
//        public short? GiroUtilizzoNitro { get; set; }

//        [Display(Name = "Posizione finale", Order = 5)]
//        [Required]
//        [RegularExpression(@"^\d+$", ErrorMessage = "I secondi totali devono essere un numero intero non negativo.")]
//        public short posizioneFinale { get; set; }

//        [Display(Name = "Distanza percorsa (m)", Order = 6)]
//        [Required]
//        [RegularExpression(@"^\d+([.,]\d+)?$", ErrorMessage = "La distanza non può essere negativa.")]
//        public double Distanza { get; set; }

//        [Display(Name = "Finita", Order = 7)]
//        public bool Finita { get; set; }

//        [Display(Name = "Data inizio", Order = 10)]
//        public DateTime DataInizio { get; set; }

//    }
}
