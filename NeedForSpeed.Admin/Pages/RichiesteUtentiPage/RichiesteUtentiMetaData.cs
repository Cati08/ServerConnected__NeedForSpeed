using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Classes;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeedForSpeed.Admin.Pages.RichiesteUtentiPage
{
    /// <summary>
    /// <see cref="RichiesteUtentiLista"/>
    /// </summary>
    public class RichiesteUtentiMetaData
    {
        [Key]
        [ReadOnly(true)]
        [Display(Name = "Id", Order = 1)]
        [Filter(Name = "Id", Order = 1, FilterCondition = FilterConditions.Equal)]
        public Guid Id { get; set; }

        [Display(Name = "Macchina", Order = 2)]
        [Filter(Name = "Macchina", Order = 2, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Macchine), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        public string NomeMacchina { get; set; }

        [Display(Name = "Utente", Order = 3)]
        [Filter(Name = "Utente", Order = 3, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Utenti), "Username", null, new[] { "Username" }, AllowNullValue = true)]
        public string NomeUtente { get; set; }

        [Display(Name = "Campionato", Order = 4)]
        [Filter(Name = "Campionato", Order = 4, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Campionati), "Nome", null, new[] { "Nome" }, AllowNullValue = true)]
        [Icon(Id = 0, CssClass = ConfigStatic.CssIcon_Croce)]
        [ReplaceValue("", 0)]
        public string NomeCampionato { get; set; }

        [Display(Name = "Data inizio del campionato", Order = 5)]
        [Filter(Name = "Data inizio del campionato", Order = 5)]
        [DisplayField(Format = "dd/MM/yyyy")]
        [ReplaceValue("", " -- non fa parte di un campionato -- ")]
        public DateTime? DataCampionato { get; set; }

        [Display(Name = "Data richiesta", Order = 6)]
        [Filter(Name = "Data richiesta", Order = 6)]
        //[DisplayField(Format = "dd/MM/yyyy")]
        [DisplayField(Format = "dd/MM/yyyy HH:mm:ss")]
        public DateTime DataRichiesta { get; set; }


        [Display(Name = "Esito", AutoGenerateFilter = false, Order = 7)]
        [Icon(Id = 0, CssClass = ConfigStatic.CssIcon_Croce)]
        [Icon(Id = 1, CssClass = ConfigStatic.CssIcon_Spunta)]
        [Icon(Id = 2, CssClass = "far fa-bell")]
        [ReplaceValue("False", 0)]
        [ReplaceValue("True", 1)]
        [ReplaceValue("", 2)]
        public bool? Esito { get; set; }



    }
}
/*
 
 */