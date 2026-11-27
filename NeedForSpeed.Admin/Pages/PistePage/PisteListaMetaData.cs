using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.PistePage
{
    /// <summary>
    /// <see cref="PisteLista"/>
    /// </summary>
    public class PisteListaMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]

        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Tipo terreno", Order = 3)]
        [Filter(Name = "Tipo terreno", Order = 3, FilterCondition = FilterConditions.Contains)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair("Asfalto", "Asfalto")]
        [KeyValuePair("Fango", "Fango")]
        [KeyValuePair("Terra", "Terra")]
        [KeyValuePair("Ghiaia", "Ghiaia")]
        [KeyValuePair("Sterrato", "Sterrato")]
        public string TipoTerreno { get; set; }

        [Display(Name = "Lunghezza (Km)",AutoGenerateFilter = true, Order = 4)]
        [Filter(Name = "Lunghezza (m)", Order = 2, DontApplyFilterOnQuery = true)] //IMPORTANTE PER LA LOGICA DEL FILTRO CUSTOM
        public int Lunghezza { get; set; }
    }

    /// <summary>
    /// <see cref="Piste"/>
    /// </summary>
    public class PisteDettaglioMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Required(ErrorMessage = "Il nome è obbligatorio")]
        [StringLength(32)]
        public string Nome { get; set; }

        [Display(Name = "Tipo terreno", Order = 3)]
        [DropDownList(AllowNullValue = false)]
        [KeyValuePair("Asfalto", "Asfalto")]
        [KeyValuePair("Fango", "Fango")]
        [KeyValuePair("Terra", "Terra")]
        [KeyValuePair("Ghiaia", "Ghiaia")]
        [KeyValuePair("Sterrato", "Sterrato")]
        [Required(ErrorMessage = "Il tipo di terreno è obbligatorio")]
        public string TipoTerreno { get; set; }

        [Display(Name = "Lunghezza (Km)", Order = 4)]
        [Required(ErrorMessage = "La lunghezza è obbligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La lunghezza deve essere maggiore di zero")]
        public int Lunghezza { get; set; }
    }


}
