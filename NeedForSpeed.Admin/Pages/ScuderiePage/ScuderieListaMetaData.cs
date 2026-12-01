using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.Pages.ScuderiePage
{
    /// <summary>
    /// <see cref="ScuderieLista"/>
    /// </summary>
    public class ScuderieListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }
    }

    /// <summary>
    /// <see cref="Scuderie"/>
    /// </summary>
    public class ScuderieDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Required(ErrorMessage = "Il nome è obbligatorio")]
        [StringLength(32)]
        public string Nome { get; set; }

        [Display(Name = "Piloti", Order = 3)]
        [RelationalModal(typeof(PilotiScuderie), nameof(Piloti.Cognome),
            TEntityRelationLevel2 = typeof(Piloti),
            View = RelationResultView.Grid,
            MetaDataGridView = typeof(ScuderiePilotiGrigliaMetaData),       // colonne della griglia nel dettaglio
            MetaDataModalList = typeof(ScuderiePilotiModalListMetaData),    // colonne/filtri della ricerca nella modal "Aggiungi"
            OrderByCondition = $"x => x.{nameof(Piloti.Cognome)}")]
        public virtual ICollection<PilotiScuderie> PilotiScuderie { get; set; } = new List<PilotiScuderie>();

        [Display(Name = "Macchine", Order = 4)]
        [RelationalModal(typeof(MacchineScuderie), nameof(Macchine.Nome),
            TEntityRelationLevel2 = typeof(Macchine),
            View = RelationResultView.Grid,
            MetaDataGridView = typeof(ScuderieMacchineGrigliaMetaData),       // colonne della griglia nel dettaglio
            MetaDataModalList = typeof(ScuderieMacchineModalListMetaData),    // colonne/filtri della ricerca nella modal "Aggiungi"
            OrderByCondition = $"x => x.{nameof(Macchine.Nome)}")]
        public virtual ICollection<MacchineScuderie> MacchineScuderie { get; set; } = new List<MacchineScuderie>();
    }

    /// <summary>
    /// Colonne della griglia dei piloti della scuderia (entità <see cref="Piloti"/>).
    /// </summary>
    public class ScuderiePilotiGrigliaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        public string Nome { get; set; }

        [Display(Name = "Cognome", Order = 2)]
        public string Cognome { get; set; }

        [Display(Name = "Esperienza", Order = 3)]
        public int Esperienza { get; set; }
    }

    /// <summary>
    /// Lista di ricerca nella modal "Aggiungi piloti" (entità <see cref="Piloti"/>).
    /// </summary>
    public class ScuderiePilotiModalListMetaData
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

        [Display(Name = "Esperienza", Order = 3)]
        public int Esperienza { get; set; }
    }

    /// <summary>
    /// Colonne della griglia delle macchine della scuderia (entità <see cref="Macchine"/>).
    /// </summary>
    public class ScuderieMacchineGrigliaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 2)]
        public string Tipo { get; set; }

        [Display(Name = "Velocità", Order = 3)]
        public double Velocita { get; set; }
    }

    /// <summary>
    /// Lista di ricerca nella modal "Aggiungi macchine" (entità <see cref="Macchine"/>).
    /// </summary>
    public class ScuderieMacchineModalListMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Tipo", Order = 2)]
        [Filter(Name = "Tipo", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Tipo { get; set; }

        [Display(Name = "Velocità", Order = 3)]
        public double Velocita { get; set; }
    }
}
