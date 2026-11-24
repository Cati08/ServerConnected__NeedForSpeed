using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using NeedForSpeed.Admin.Pages.MacchineCampionatiPage;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.CampionatiPistePage
{
    /// <summary>
    /// <see cref="CampionatiPisteLista"/>
    /// </summary>
    public class CampionatiPisteListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 2)]
        [Filter(Name = "Campionato", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string NomeCampionato { get; set; }

        [Display(Name = "Pista", Order = 3)]
        [Filter(Name = "Pista", Order = 3, FilterCondition = FilterConditions.Contains)]
        public string NomePista { get; set; }

        [Display(Name = "Tipo terreno", Order = 4)]
        [Filter(Name = "Tipo terreno", Order = 4, FilterCondition = FilterConditions.Contains)]
        public string TipoTerreno { get; set; }

        [Display(Name = "Lunghezza", Order = 5)]
        [Filter(Name = "Lunghezza", Order = 5)]
        public int Lunghezza { get; set; }

        [Display(Name = "Data inizio", Order = 6)]
        [Filter(Name = "Data inizio", Order = 6, FilterCondition = FilterConditions.Equal)]

        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime? DataInizio { get; set; }
    }

    /// <summary>
    /// <see cref="CampionatiPiste"/>
    /// </summary>
    public class CampionatiPisteDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 2)]
        [Required(ErrorMessage = "Il campionato è obbligatorio")]
        [DropDownList(typeof(Campionati), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
        public Guid IdCampionato { get; set; }

        [Display(Name = "Pista", Order = 3)]
        [Required(ErrorMessage = "La pista è obbligatoria")]
        [DropDownList(typeof(Piste), "Id", null, new[] { "Nome" }, AllowNullValue = false)]
        public Guid IdPista { get; set; }

        [Display(Name = "Data inizio", Order = 4)]
        public DateTime? DataInizio { get; set; }

        [Display(Name = "Piste")]
        [RelationalModal(typeof(MacchinePiste), nameof(MacchinePiste),
    TEntityRelationLevel2 = typeof(Piste),
    MetaDataModalList = typeof(MacchineCampionatiListaMetaData),
    View = RelationResultView.Grid,
    OrderByCondition = $"x => x.{nameof(MacchinePiste)}",
    URLPreviewPage = "ruoli/true")] // modal preview per visualizzare il dettaglio del ruolo

        public virtual ICollection<MacchinePiste> MacchinePiste { get; set; } = new List<MacchinePiste>();

    }
}
