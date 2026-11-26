

using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.UsersPage.PilotiUserPage
{

    /// <summary>
    /// <see cref="PilotiPisteLista"/>
    /// </summary>
    public class PilotiUserMetaData
    {
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Pilota", Order = 1)]
        [Filter(Name = "Pilota", Order = 1, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Piloti), "Id", null, new[] { "Nome", " ", "Cognome" }, AllowNullValue = true)]

        public string NominativoPilota { get; set; }

        [Display(Name = "Pista", Order = 2)]
        [Filter(Name = "Pista", Order = 2, FilterCondition = FilterConditions.Contains)]
        [DropDownList(typeof(Piste), "Id", null, new[] { "Nome" }, AllowNullValue = true)]

        public string NomePista { get; set; }

        [Display(Name = "Esperienza", AutoGenerateFilter = false, Order = 3)]
        public int Esperienza { get; set; }
    }
}
