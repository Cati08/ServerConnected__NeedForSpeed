using Microsoft.EntityFrameworkCore;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.PistePage
{
    public class PisteUsersListaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Required]
        [Display(Name = "Tipo di Terreno", Order = 2)]
        [Filter(Name = "Tipo di Terreno", Order = 2, FilterCondition = FilterConditions.Contains)]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair("Asfalto", "Asfalto")]
        [KeyValuePair("Fango", "Fango")]
        [KeyValuePair("Terra", "Terra")]
        [KeyValuePair("Ghiaia", "Ghiaia")]
        [KeyValuePair("Sterrato", "Sterrato")]
        public string TipoTerreno { get; set; }

        [Display(Name = " Lunghezza (m)", Order = 3)]
        [Filter(Name = "Lunghezza (m)", Order = 3, DontApplyFilterOnQuery = true)] //IMPORTANTE PER LA LOGICA DEL FILTRO CUSTOM

        public int Lunghezza { get; set; }

    }
    public class PisteUsersDettaglioMetaData
    {
        [Key]
        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Required]
        [Display(Name = "Tipo di Terreno", Order = 2)]
        [Filter(Name = "Tipo di Terreno", Order = 2, FilterCondition = FilterConditions.Contains)]

        public string TipoTerreno { get; set; }

        [Display(Name = " Lunghezza", Order = 3)]
        [Filter(Name = "Lunghezza", Order = 3, FilterCondition = FilterConditions.Contains)]
        public int Lunghezza { get; set; }

    }

    
}
