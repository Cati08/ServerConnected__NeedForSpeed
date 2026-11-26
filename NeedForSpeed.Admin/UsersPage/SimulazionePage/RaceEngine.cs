namespace NeedForSpeed.Admin.UsersPage.SimulazionePage
{
    // ------------------------------------------------------------------
    //  Porting della logica del progetto console (GeneralCar + sottoclassi,
    //  RaceTrack, RaceResult) senza Console e senza stato statico.
    //  Non dipende dal database: lavora su CarSpec / TrackSpec.
    // ------------------------------------------------------------------

    public enum TipoEvento { Nessuno, DannoGomme, RiparazioneGomme, Pioggia, MotoreBruciato }
    public enum TipoVeicolo { Generico, Sportiva, Elettrica, Fuoristrada, Moto }

    /// <summary>Dati di una macchina (copiati dalla tabella Macchine).</summary>
    public record CarSpec(
        Guid Id,
        string Nome,
        string Tipo,
        double Velocita,
        double CarburanteMax,
        double ConsumoCarburante,
        double SaluteMaxGomme,
        double ConsumoGomme,
        int ModalitaNitro,
        double VelocitaNitro,
        double ConsumoNitro);

    /// <summary>Dati di una pista (copiati dalla tabella Piste).</summary>
    public record TrackSpec(Guid Id, string Nome, int Lunghezza, string Terreno);

    public class LapLog
    {
        public int Giro { get; set; }
        public double Distanza { get; set; }
        public double Carburante { get; set; }
        public double Gomme { get; set; }
        public string? Evento { get; set; }
        public bool Nitro { get; set; }   // true nel giro in cui viene attivato il nitro
    }

    public class CarRaceResult
    {
        public CarSpec Car { get; set; } = null!;
        public bool Finita { get; set; }
        public double Tempo { get; set; }          // secondi
        public double Distanza { get; set; }
        public string Esito { get; set; } = "";
        public int Posizione { get; set; }
        public int Punti { get; set; }
        public List<LapLog> Giri { get; set; } = new();
        public List<string> Note { get; set; } = new();
        public int? GiroNitro { get; set; }   // giro in cui è stato usato il nitro (null = non usato)
    }

    public class RaceOutcome
    {
        public TrackSpec Track { get; set; } = null!;
        public List<CarRaceResult> Classifica { get; set; } = new();
    }

    public class ChampionshipStanding
    {
        public CarSpec Car { get; set; } = null!;
        public int Posizione { get; set; }
        public int Punti { get; set; }
        public int Vittorie { get; set; }
        public int Ritiri { get; set; }
        public double TempoTotale { get; set; }
    }

    public class RaceEngine
    {
        // Punti stile F1, solo a chi taglia il traguardo
        public static readonly int[] PuntiPerPosizione = { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 };

        private const int MaxGiri = 5000; // sicurezza anti-loop infinito

        private readonly Random _rnd;

        public RaceEngine(int? seed = null)
        {
            _rnd = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        // ----------------------------------------------------------------
        //  API pubblica
        // ----------------------------------------------------------------

        /// <summary>Una gara: ogni macchina corre da sola sulla pista (come nel progetto console), poi si fa la classifica.</summary>
        public RaceOutcome SimulateRace(TrackSpec track, IEnumerable<CarSpec> cars)
        {
            var results = cars.Select(c => RunCar(track, c)).ToList();

            // Prima chi ha finito (tempo crescente, a parità chi ha più distanza),
            // poi chi si è ritirato (distanza decrescente)
            var ordered = results.Where(r => r.Finita)
                                 .OrderBy(r => r.Tempo)
                                 .ThenByDescending(r => r.Distanza)
                                 .Concat(results.Where(r => !r.Finita)
                                                .OrderByDescending(r => r.Distanza))
                                 .ToList();

            for (int i = 0; i < ordered.Count; i++)
            {
                ordered[i].Posizione = i + 1;
                ordered[i].Punti = ordered[i].Finita && i < PuntiPerPosizione.Length ? PuntiPerPosizione[i] : 0;
            }

            return new RaceOutcome { Track = track, Classifica = ordered };
        }

        /// <summary>Campionato = serie di gare sulle piste indicate, con le macchine "nuove" ad ogni gara.</summary>
        public List<RaceOutcome> SimulateChampionship(IEnumerable<TrackSpec> tracks, IEnumerable<CarSpec> cars)
        {
            var carList = cars.ToList();
            return tracks.Select(t => SimulateRace(t, carList)).ToList();
        }

        public static List<ChampionshipStanding> ComputeStandings(IEnumerable<RaceOutcome> races)
        {
            var map = new Dictionary<Guid, ChampionshipStanding>();
            foreach (var race in races)
            {
                foreach (var r in race.Classifica)
                {
                    if (!map.TryGetValue(r.Car.Id, out var s))
                        map[r.Car.Id] = s = new ChampionshipStanding { Car = r.Car };

                    s.Punti += r.Punti;
                    s.TempoTotale += r.Tempo;
                    if (r.Posizione == 1 && r.Finita) s.Vittorie++;
                    if (!r.Finita) s.Ritiri++;
                }
            }

            var list = map.Values
                          .OrderByDescending(s => s.Punti)
                          .ThenByDescending(s => s.Vittorie)
                          .ThenBy(s => s.Ritiri)
                          .ThenBy(s => s.TempoTotale)
                          .ToList();
            for (int i = 0; i < list.Count; i++) list[i].Posizione = i + 1;
            return list;
        }

        public static string FormatTempo(double sec)
        {
            int s = (int)sec;
            return $"{s / 3600}h {(s % 3600) / 60:D2}m {s % 60:D2}s";
        }

        public static TipoVeicolo ParseTipo(string? tipo)
        {
            var t = (tipo ?? "").ToLowerInvariant();
            if (t.Contains("sport")) return TipoVeicolo.Sportiva;
            if (t.Contains("elett")) return TipoVeicolo.Elettrica;
            if (t.Contains("fuori") || t.Contains("off")) return TipoVeicolo.Fuoristrada;
            if (t.Contains("moto") || t.Contains("bike")) return TipoVeicolo.Moto;
            return TipoVeicolo.Generico;
        }

        // ----------------------------------------------------------------
        //  Stato mutabile di una macchina durante la gara
        // ----------------------------------------------------------------
        private sealed class CarSim
        {
            public CarSpec Spec = null!;
            public TipoVeicolo Tipo;
            public double Speed, Distance, Fuel, Tire, Time;
            public bool CanDrive = true, CanNitro = true;
            public int? GiroNitro;
            public bool TerrainApplied, TireWarnApplied;
            public List<string> Notes = new();
        }

        // ----------------------------------------------------------------
        //  RaceTrack.TryFinishTrack
        // ----------------------------------------------------------------
        private CarRaceResult RunCar(TrackSpec track, CarSpec spec)
        {
            var car = new CarSim
            {
                Spec = spec,
                Tipo = ParseTipo(spec.Tipo),
                Speed = Math.Abs(spec.Velocita),
                Fuel = spec.CarburanteMax,
                Tire = spec.SaluteMaxGomme > 0 ? spec.SaluteMaxGomme : 100
            };

            var giri = new List<LapLog>();
            int giro = 0;
            bool finita = false;

            // Dati non validi: nel progetto console venivano richiesti da tastiera
            if (car.Speed <= 0 || spec.ConsumoCarburante <= 0)
            {
                car.CanDrive = false;
                car.Notes.Add("Velocità o consumo carburante non validi");
            }

            while (true)
            {
                if (car.Distance >= track.Lunghezza) { finita = true; break; }
                if (!car.CanDrive) break;
                if (giro >= MaxGiri) break;

                giro++;
                string? evento = DoRandomEvent(car);
                Drive(car, track, giro);

                giri.Add(new LapLog
                {
                    Giro = giro,
                    Distanza = car.Distance,
                    Carburante = Math.Max(0, car.Fuel),
                    Gomme = Math.Max(0, car.Tire),
                    Evento = evento,
                    Nitro = car.GiroNitro == giro
                });
            }

            string esito = finita ? "Finita"
                : car.Tire <= 0 ? "Ritirata: gomme forate"
                : car.Fuel <= 0 ? "Ritirata: carburante esaurito"
                : "Ritirata";

            return new CarRaceResult
            {
                Car = spec,
                Finita = finita,
                Tempo = car.Time,
                Distanza = car.Distance,
                Esito = esito,
                Giri = giri,
                Note = car.Notes,
                GiroNitro = car.GiroNitro
            };
        }

        // ----------------------------------------------------------------
        //  RaceTrack.DoRandomEvent
        // ----------------------------------------------------------------
        private string? DoRandomEvent(CarSim car)
        {
            int roll = _rnd.Next(1, 1001); // 1..1000
            var evento = roll <= 950 ? TipoEvento.Nessuno
                       : roll <= 980 ? TipoEvento.DannoGomme
                       : roll <= 990 ? TipoEvento.RiparazioneGomme
                       : roll <= 999 ? TipoEvento.Pioggia
                       : TipoEvento.MotoreBruciato;

            switch (evento)
            {
                case TipoEvento.DannoGomme: car.Tire -= 12; return "Gomme danneggiate (-12)";
                case TipoEvento.RiparazioneGomme: car.Tire += 50; return "Gomme riparate (+50)";
                case TipoEvento.Pioggia: car.Tire -= 15; return "Pioggia improvvisa (-15 gomme)";
                case TipoEvento.MotoreBruciato: car.CanDrive = false; return "Motore in avaria";
                default: return null;
            }
        }

        // ----------------------------------------------------------------
        //  GeneralCar.Drive + override delle sottoclassi
        // ----------------------------------------------------------------
        private void Drive(CarSim c, TrackSpec track, int giro)
        {
            // ElectricCar: rigenera 2 di carica a ogni giro (limitata al massimo)
            if (c.Tipo == TipoVeicolo.Elettrica)
                c.Fuel = Math.Min(c.Fuel + 2, c.Spec.CarburanteMax);

            ApplyTerrain(c, track);
            CheckForTireDamage(c);
            CheckIfIsInAvaria(c);
            if (!c.CanDrive) return;

            double drain = c.Spec.ConsumoCarburante;

            if (c.Fuel >= drain)
            {
                c.Distance += c.Speed;
                c.Fuel -= drain;
                c.Time += 10;
                c.Tire -= c.Spec.ConsumoGomme;
            }
            else if (c.Fuel > 0)
            {
                // Carburante insufficiente per un giro intero: percorre solo la frazione
                double frac = c.Fuel / drain;
                c.Distance += c.Speed * frac;
                c.Time += frac * 10;
                c.Tire -= c.Spec.ConsumoGomme * frac;
                c.Fuel = 0;
            }

            TryUseNitro(c, track.Lunghezza, giro);
            CheckIfIsInAvaria(c);
        }

        private static void ApplyTerrain(CarSim c, TrackSpec track)
        {
            if (c.TerrainApplied) return;
            c.TerrainApplied = true;

            string terr = track.Terreno ?? "";
            bool difficile = terr.Equals("Ghiaia", StringComparison.OrdinalIgnoreCase)
                          || terr.Equals("Fango", StringComparison.OrdinalIgnoreCase);

            switch (c.Tipo)
            {
                case TipoVeicolo.Sportiva:
                case TipoVeicolo.Elettrica:
                    if (difficile) { c.Speed *= 0.9; c.Notes.Add($"Terreno difficile ({terr}): velocità -10%"); }
                    else if (terr.Equals("Asfalto", StringComparison.OrdinalIgnoreCase)) { c.Speed *= 1.1; c.Notes.Add("Asfalto: velocità +10%"); }
                    break;

                case TipoVeicolo.Moto:
                    if (difficile) { c.Speed *= 0.9; c.Notes.Add($"Terreno difficile ({terr}): velocità -10%"); }
                    else if (terr.Equals("Sterrato", StringComparison.OrdinalIgnoreCase)) { c.Speed *= 1.1; c.Notes.Add("Sterrato: velocità +10%"); }
                    break;

                case TipoVeicolo.Fuoristrada:
                    c.Notes.Add($"Nessuna penalità di velocità su {terr}");
                    break;
            }
        }

        private static void CheckForTireDamage(CarSim c)
        {
            if (c.Tire > 0 && c.Tire < 20)
            {
                // Nel progetto console il -40% veniva riapplicato a ogni giro (si accumulava);
                // qui lo applico una sola volta come dice il messaggio originale.
                if (!c.TireWarnApplied)
                {
                    c.Speed *= 0.6;
                    c.TireWarnApplied = true;
                    c.Notes.Add("Gomme molto usurate: velocità -40%");
                }
            }
            else if (c.Tire <= 0)
            {
                c.Speed = 0;
                c.Tire = 0;
                c.CanDrive = false;
            }
        }

        private static void CheckIfIsInAvaria(CarSim c)
        {
            if (c.Fuel <= 0 || c.Tire <= 0) c.CanDrive = false;
        }

        // ----------------------------------------------------------------
        //  Nitro
        // ----------------------------------------------------------------
        private void TryUseNitro(CarSim c, int trackLength, int giro)
        {
            if (!c.CanNitro || !c.CanDrive) return;

            double drain = c.Spec.ConsumoCarburante;
            double nitroSpeed = c.Spec.VelocitaNitro;
            double nitroDrain = c.Spec.ConsumoNitro;

            switch (c.Spec.ModalitaNitro)
            {
                case 1: // primo giro
                    if (giro == 1) AttivaNitro(c, giro);
                    break;

                case 2: // momento casuale o vicino al traguardo
                    int tot = (int)(c.Spec.CarburanteMax / drain);
                    int momento = _rnd.Next(giro, Math.Max(tot, giro) + 1);
                    if (trackLength - c.Distance <= nitroSpeed) AttivaNitro(c, giro);
                    if (c.CanNitro && giro == momento) AttivaNitro(c, giro);
                    break;

                case 3: // carburante quasi finito
                    if (c.Fuel <= nitroDrain) AttivaNitro(c, giro);
                    if (c.CanNitro && c.Fuel - drain <= nitroDrain) AttivaNitro(c, giro);
                    break;

                case 4: // all'ultimo momento utile
                    int giriRimanenti = (int)Math.Floor(c.Fuel / drain);
                    int giriMaxTotali = (int)Math.Ceiling(trackLength / c.Speed);
                    if (giro == giriMaxTotali) AttivaNitro(c, giro);
                    else if (giro == giriMaxTotali - 1 && trackLength - c.Distance <= nitroSpeed) AttivaNitro(c, giro);
                    else if (giriRimanenti <= 1 && giro < giriMaxTotali) AttivaNitro(c, giro);
                    break;
            }
        }

        private static void AttivaNitro(CarSim c, int giro)
        {
            if (!c.CanNitro) return;
            c.Distance += c.Spec.VelocitaNitro;
            c.Fuel -= c.Spec.ConsumoNitro;
            c.CanNitro = false;
            c.GiroNitro = giro;
            c.Notes.Add($"Nitro attivato al giro {giro}");
        }
    }
}
