using DocumentFormat.OpenXml.Office2010.ExcelAc;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.Pages.CampionatiPage
{
    /// <summary>
    /// <see cref="CampionatiLista"/>
    /// </summary>
    public class CampionatiListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Durata (giorni)", Order = 3)]
        [Filter(Name = "Durata (giorni)", Order = 3, DontApplyFilterOnQuery = true)] //IMPORTANTE PER LA LOGICA DEL FILTRO CUSTOM

        public int Durata { get; set; }

        [Display(Name = "Data inizio", Order = 4)]
        [Filter(Name = "Data inizio", Order = 4, FilterCondition = FilterConditions.Equal)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }

    }



    /// <summary>
    /// <see cref="Campionati"/>
    /// </summary>
    public class CampionatiDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Required(ErrorMessage = "Il nome è obbligatorio")]
        [StringLength(30)]
        public string Nome { get; set; }

        [Display(Name = "Durata (giorni)", Order = 3)]
        [Required(ErrorMessage = "La durata è obbligatoria")]
        [RegularExpression(@"^(?!0+$)\d+$", ErrorMessage = "La durata deve essere un numero intero maggiore di 0.")]
        public int Durata { get; set; }

        [Display(Name = "Data inizio", Order = 4)]
        [DisplayField(Format = "dd/MM/yyyy")]
        [Filter(Name = "Data inizio", Order = 4, FilterCondition = FilterConditions.Equal)]
        public DateTime DataInizio { get; set; }

        [Display(Name = "Piste", Order = 5)]
        [RelationalModal(typeof(CampionatiPiste), nameof(Piste.Nome),
            TEntityRelationLevel2 = typeof(Piste),
            View = RelationResultView.Grid,
            MetaDataGridView = typeof(PisteGrigliaMetaData),          // colonne della griglia nel dettaglio
            MetaDataModalList = typeof(PisteModalListMetaData),       // colonne/filtri della ricerca nella modal "Aggiungi"
            AllowRelationEdit = true,                                 // permette di cambiare la DataInizio della pista nel campionato
            RelationEditMetaData = typeof(CampionatiPisteEditMetaData),
            OrderByCondition = $"x => x.{nameof(Piste.Nome)}",
            ModalOnAddRelationEventName = Constants_Campionati.EventPistaAggiunta,
            EditModalOnCloseEventName = Constants_Campionati.EventPistaModificata)]
        public virtual ICollection<CampionatiPiste> CampionatiPiste { get; set; } = new List<CampionatiPiste>();

        [Display(Name = "Macchine", Order = 6)]
        [RelationalModal(typeof(MacchineCampionati), nameof(Macchine.Nome),
            TEntityRelationLevel2 = typeof(Macchine),
            View = RelationResultView.Grid,
            MetaDataGridView = typeof(CampionatiMacchineGrigliaMetaData),       // colonne della griglia nel dettaglio
            MetaDataModalList = typeof(CampionatiMacchineModalListMetaData),    // colonne/filtri della ricerca nella modal "Aggiungi"
            OrderByCondition = $"x => x.{nameof(Macchine.Nome)}")]
        public virtual ICollection<MacchineCampionati> MacchineCampionati { get; set; } = new List<MacchineCampionati>();
    }

    /// <summary>Nome degli eventi generici usati dal dettaglio campionati.</summary>
    public static class Constants_Campionati
    {
        public const string EventPistaAggiunta = "Campionati_PistaAggiunta";
        public const string EventPistaModificata = "Campionati_PistaModificata";
    }

    /// <summary>
    /// Colonne della griglia delle piste associate (entità <see cref="Piste"/>).
    /// </summary>
    public class PisteGrigliaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        public string Nome { get; set; }

        [Display(Name = "Lunghezza (m)", Order = 2)]
        public int Lunghezza { get; set; }

        [Display(Name = "Tipo terreno", Order = 3)]
        public string TipoTerreno { get; set; }
    }

    /// <summary>
    /// Lista di ricerca nella modal "Aggiungi piste" (entità <see cref="Piste"/>).
    /// </summary>
    public class PisteModalListMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Lunghezza (m)", Order = 2)]
        public int Lunghezza { get; set; }

        [Display(Name = "Tipo terreno", Order = 3)]
        [Filter(Name = "Tipo terreno", Order = 3, FilterCondition = FilterConditions.Contains)]
        public string TipoTerreno { get; set; }
    }

    /// <summary>
    /// Colonne della griglia delle macchine iscritte (entità <see cref="Macchine"/>).
    /// </summary>
    public class CampionatiMacchineGrigliaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        public string Nome { get; set; }
    }

    /// <summary>
    /// Lista di ricerca nella modal "Aggiungi macchine" (entità <see cref="Macchine"/>).
    /// </summary>
    public class CampionatiMacchineModalListMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }
    }

    /// <summary>
    /// Modal di modifica della relazione (entità <see cref="CampionatiPiste"/>): solo la data.
    /// </summary>
    public class CampionatiPisteEditMetaData
    {
        [Key]
        [Display(AutoGenerateField = false)]
        public Guid Id { get; set; }

        [Display(AutoGenerateField = false)]
        public Guid IdCampionato { get; set; }

        [Display(AutoGenerateField = false)]
        public Guid IdPista { get; set; }

        [Display(Name = "Data inizio", Order = 1)]
        [Required(ErrorMessage = "La data di inizio è obbligatoria")]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }
    }
}
