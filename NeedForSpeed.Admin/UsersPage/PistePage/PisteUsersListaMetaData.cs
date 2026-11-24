using Microsoft.EntityFrameworkCore;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.PistePage
{
    public class PisteUsersListaMetaData
    {
        [Key]
        public Guid Id { get; set; }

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
