using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;

namespace NeedForSpeed.Admin.Classes
{
    /// <summary>
    /// Regola: uno stesso pilota non può gareggiare nella stessa gara/campionato con due macchine diverse.
    /// Le macchine senza pilota non hanno vincoli.
    /// </summary>
    public static class PartecipazioneRules
    {
        private record Voce(Guid IdMacchina, string Macchina, Guid IdPilota, string Pilota);

        /// <summary>
        /// Controlla le macchine scelte per una gara. Con <paramref name="idCampionato"/> controlla anche le macchine
        /// già iscritte a quel campionato (lo stesso pilota non può avere due macchine nello stesso campionato).
        /// Ritorna null se è tutto a posto, altrimenti il messaggio da mostrare.
        /// </summary>
        public static async Task<string?> VerificaPilotiUniciAsync(MainDbContext db, IEnumerable<Guid> carIds, Guid? idCampionato)
        {
            var ids = carIds.Distinct().ToList();

            var scelte = await CaricaAsync(db, m => ids.Contains(m.Id));

            var errore = CercaDoppioni(scelte);
            if (errore != null || !idCampionato.HasValue)
                return errore;

            // macchine già iscritte al campionato (e non scelte ora) con lo stesso pilota di una macchina scelta
            var pilotiScelti = scelte.Select(x => x.IdPilota).ToHashSet();
            var iscritte = await db.Set<MacchineCampionati>().AsNoTracking()
                .Where(mc => mc.IdCampionato == idCampionato.Value && !ids.Contains(mc.IdMacchina))
                .Select(mc => mc.IdMacchina)
                .ToListAsync();

            var giaIscritte = await CaricaAsync(db, m => iscritte.Contains(m.Id));
            var conflitti = giaIscritte.Where(x => pilotiScelti.Contains(x.IdPilota)).ToList();
            if (conflitti.Count == 0)
                return null;

            var righe = conflitti.Select(c =>
                $"{c.Pilota}: {c.Macchina} è già iscritta al campionato, ma hai scelto anche " +
                string.Join(", ", scelte.Where(s => s.IdPilota == c.IdPilota).Select(s => s.Macchina)));
            return "Un pilota non può gareggiare nello stesso campionato con due macchine diverse. " + string.Join("; ", righe) + ".";
        }

        /// <summary>
        /// Versione per i salvataggi sincroni (dettaglio campionato): controlla solo che tra le macchine date
        /// non ce ne siano due dello stesso pilota. Ritorna null se è tutto a posto.
        /// </summary>
        public static string? VerificaPilotiUnici(MainDbContext db, IEnumerable<Guid> carIds)
        {
            var ids = carIds.Distinct().ToList();
            var voci = db.Set<Macchine>().AsNoTracking()
                .Where(m => ids.Contains(m.Id) && m.IdPilota != null)
                .Select(m => new Voce(m.Id, m.Nome, m.IdPilota!.Value, m.IdPilotaNavigation.Nome + " " + m.IdPilotaNavigation.Cognome))
                .ToList();

            return CercaDoppioni(voci);
        }

        private static async Task<List<Voce>> CaricaAsync(MainDbContext db, System.Linq.Expressions.Expression<Func<Macchine, bool>> filtro)
            => await db.Set<Macchine>().AsNoTracking()
                .Where(filtro)
                .Where(m => m.IdPilota != null)
                .Select(m => new Voce(m.Id, m.Nome, m.IdPilota!.Value, m.IdPilotaNavigation.Nome + " " + m.IdPilotaNavigation.Cognome))
                .ToListAsync();

        private static string? CercaDoppioni(IEnumerable<Voce> voci)
        {
            var doppi = voci.GroupBy(v => v.IdPilota).Where(g => g.Count() > 1).ToList();
            if (doppi.Count == 0)
                return null;

            var righe = doppi.Select(g => $"{g.First().Pilota} ({string.Join(", ", g.Select(v => v.Macchina))})");
            return "Un pilota non può gareggiare con due macchine diverse nella stessa gara/campionato. " +
                   "Piloti con più macchine: " + string.Join("; ", righe) + ".";
        }
    }
}
