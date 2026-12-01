using Microsoft.EntityFrameworkCore;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.CampionatiUserPage
{
    /// <summary>
    /// Lista campionati lato utente (sola lettura) - entità <c>CampionatiLista</c>
    /// </summary>
    public class CampionatiUserListaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        [Filter(Name = "Nome", Order = 1, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Durata (giorni)", Order = 2)]
        [Filter(Name = "Durata (giorni)", Order = 2, DontApplyFilterOnQuery = true)]
        public int Durata { get; set; }

        [Display(Name = "Data inizio", Order = 3)]
        [Filter(Name = "Data inizio", Order = 3, FilterCondition = FilterConditions.Equal)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }
    }

    /// <summary>
    /// Dettaglio campionato lato utente (sola lettura) - entità <c>Campionati</c>.
    /// Piste e macchine non sono qui: vengono mostrate a parte nella pagina.
    /// </summary>
    public class CampionatiUserDettaglioMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 1)]
        public string Nome { get; set; }

        [Display(Name = "Durata (giorni)", Order = 2)]
        public int Durata { get; set; }

        [Display(Name = "Data inizio", Order = 3)]
        [DisplayField(Format = "dd/MM/yyyy")]
        public DateTime DataInizio { get; set; }
    }
}
