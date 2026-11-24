using NeedForSpeed.Admin.Models;
using SmartDynamicBlazor.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeedForSpeed.Admin.UsersPage.SimulazionePage
{
    // ------------------------------------------------------------------
    //  LISTA PISTE (selezione) - SmartList<Piste>
    //  ATTENZIONE: nomi delle proprietà ipotizzati (Id, Nome, Lunghezza, TipoTerreno).
    //  Se l'entità si chiama diversamente (es. PisteLista) o le colonne sono diverse,
    //  adattare questa classe e la query in Simulazione.razor (metodo Avvia).
    //  <see cref="Piste"/>
    // ------------------------------------------------------------------
    public class PisteUsersListaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Nome", Order = 2)]
        [Filter(Name = "Nome", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }

        [Display(Name = "Lunghezza (km)", Order = 3)]
        [Filter(Name = "Lunghezza (km)", Order =  4, FilterCondition = FilterConditions.Contains)]
        public double Lunghezza { get; set; }

        [Display(Name = "Terreno", Order = 4)]
        [Filter(Name = "Terreno", Order = 4, FilterCondition = FilterConditions.Contains)]
        public string TipoTerreno { get; set; }
    }

    // ------------------------------------------------------------------
    //  LISTA CAMPIONATI (selezione in modalità campionato) - SmartList<Campionati>
    //  Le colonne "N. piste" e "Lunghezza totale" sono custom (calcolate in Simulazione.razor)
    //  <see cref="Campionati"/>
    // ------------------------------------------------------------------
    public class CampionatiUsersListaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Campionato", Order = 2)]
        [Filter(Name = "Campionato", Order = 2, FilterCondition = FilterConditions.Contains)]
        public string Nome { get; set; }
    }

    // ------------------------------------------------------------------
    //  RIGHE DEI RISULTATI (DTO usati come TEntity di SmartGrid)
    // ------------------------------------------------------------------
    public class RisultatoGaraRow
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Posizione { get; set; }
        public string Macchina { get; set; } = "";
        public string Tempo { get; set; } = "";
        public string Distanza { get; set; } = "";
        public string Esito { get; set; } = "";
        public string Nitro { get; set; } = "";
        public int Punti { get; set; }

        // Non presenti nei metadata => non vengono mostrate in griglia, servono all'ExtensionRow
        public List<LapLog> Giri { get; set; } = new();
        public List<string> Note { get; set; } = new();
    }

    public class ClassificaCampionatoRow
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Posizione { get; set; }
        public string Macchina { get; set; } = "";
        public int Punti { get; set; }
        public int Vittorie { get; set; }
        public int Ritiri { get; set; }
        public string TempoTotale { get; set; } = "";
    }

    /// <summary><see cref="RisultatoGaraRow"/> - gara singola (senza punti)</summary>
    public class RisultatoGaraSingolaMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Pos.", Order = 1)]
        public int Posizione { get; set; }

        [Display(Name = "Macchina", Order = 2)]
        public string Macchina { get; set; }

        [Display(Name = "Tempo", Order = 3)]
        public string Tempo { get; set; }

        [Display(Name = "Distanza", Order = 4)]
        public string Distanza { get; set; }

        [Display(Name = "Esito", Order = 5)]
        public string Esito { get; set; }

        [Display(Name = "Nitro", Order = 6)]
        public string Nitro { get; set; }
    }

    /// <summary><see cref="RisultatoGaraRow"/> - gara di campionato (con punti)</summary>
    public class RisultatoGaraCampionatoMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Pos.", Order = 1)]
        public int Posizione { get; set; }

        [Display(Name = "Macchina", Order = 2)]
        public string Macchina { get; set; }

        [Display(Name = "Tempo", Order = 3)]
        public string Tempo { get; set; }

        [Display(Name = "Distanza", Order = 4)]
        public string Distanza { get; set; }

        [Display(Name = "Esito", Order = 5)]
        public string Esito { get; set; }

        [Display(Name = "Nitro", Order = 6)]
        public string Nitro { get; set; }

        [Display(Name = "Punti", Order = 7)]
        public int Punti { get; set; }
    }

    /// <summary><see cref="ClassificaCampionatoRow"/></summary>
    public class ClassificaCampionatoMetaData
    {
        [Key]
        [Display(AutoGenerateField = false, AutoGenerateFilter = false)]
        public Guid Id { get; set; }

        [Display(Name = "Pos.", Order = 1)]
        public int Posizione { get; set; }

        [Display(Name = "Macchina", Order = 2)]
        public string Macchina { get; set; }

        [Display(Name = "Punti", Order = 3)]
        public int Punti { get; set; }

        [Display(Name = "Vittorie", Order = 4)]
        public int Vittorie { get; set; }

        [Display(Name = "Ritiri", Order = 5)]
        public int Ritiri { get; set; }

        [Display(Name = "Tempo totale", Order = 6)]
        public string TempoTotale { get; set; }
    }
}
