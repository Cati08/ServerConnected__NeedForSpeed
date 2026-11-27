using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace NeedForSpeed.Admin.Pages.UtentiPage
{
    /// <summary>
    /// <see cref="UtentiLista"/>
    /// </summary>
    public class UtentiMetaData
    {
        [Display(Name = "Username")]
        [Filter(Name = "Username", FilterCondition = FilterConditions.Contains)]
        public string Username { get; set; }

        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public string Password_hash { get; set; }


        [Display(Name = "Ruolo")]
        [Filter(Name = "Ruolo")]
        [DropDownList(AllowNullValue = true)]
        [KeyValuePair("Utente", "Utente")]
        [KeyValuePair("Admin", "Admin")]
        public string Ruolo { get; set; }


    }

    public class UtentiDettaglioMetaData
    {
        [Display(Name = "Username")]
        [Required(ErrorMessage = "Username obbligatorio")]
        public string Username { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Password obbligatoria")]
        public string Password_hash { get; set; }

        [Display(Name = "Ruolo")]
        [Filter(Name = "Ruolo")]
        [DropDownList(AllowNullValue = false)]
        [KeyValuePair("Utente", "Utente")]
        [KeyValuePair("Admin", "Admin")]
        public string Ruolo { get; set; }


    }
}


