using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;

namespace NeedForSpeed.Admin.Classes
{
    public static class ScuderieRules
    {
        /// Da chiamare quando un pilota viene salvato: allinea PilotiScuderie e toglie il pilota
        /// alle macchine di un'altra scuderia. Restituisce i nomi delle macchine rimaste senza pilota.
        public static List<string> ApplicaScuderiaPilota(MainDbContext db, Piloti pilota, string? vecchiaScuderia)
        {
            var senzaPilota = new List<string>();

            var scuderia = db.Set<Scuderie>().AsNoTracking().FirstOrDefault(s => s.Nome == pilota.NomeScuderia);
            if (scuderia == null)
                throw new InvalidOperationException($"La scuderia '{pilota.NomeScuderia}' non esiste.");

            var collegamenti = db.Set<PilotiScuderie>().Where(x => x.IdPilota == pilota.Id).ToList();
            var giusto = collegamenti.FirstOrDefault(x => x.IdScuderia == scuderia.Id);
            db.Set<PilotiScuderie>().RemoveRange(collegamenti.Where(x => x != giusto));
            if (giusto == null)
                db.Set<PilotiScuderie>().Add(new PilotiScuderie { Id = Guid.NewGuid(), IdPilota = pilota.Id, IdScuderia = scuderia.Id });

            if (vecchiaScuderia != null && vecchiaScuderia != pilota.NomeScuderia)
            {
                var vecchia = db.Set<Scuderie>().AsNoTracking().FirstOrDefault(s => s.Nome == vecchiaScuderia);
                var macchine = db.Set<Macchine>().Where(m => m.IdPilota == pilota.Id).ToList();

                foreach (var m in macchine)
                {
                    var righe = db.Set<MacchineScuderie>().Where(x => x.IdMacchina == m.Id).ToList();
                    Guid? scuderiaMacchina = righe.Count > 0 ? righe[0].IdScuderia : vecchia?.Id;

                    if (scuderiaMacchina == scuderia.Id)
                        continue;

                    m.IdPilota = null;
                    senzaPilota.Add(m.Nome);

                    if (righe.Count == 0 && vecchia != null)
                        db.Set<MacchineScuderie>().Add(new MacchineScuderie { Id = Guid.NewGuid(), IdMacchina = m.Id, IdScuderia = vecchia.Id });
                }
            }

            return senzaPilota;
        }

        /// Imposta la scuderia di una macchina (una sola riga in MacchineScuderie).
        public static void ImpostaScuderiaMacchina(MainDbContext db, Guid idMacchina, Guid idScuderia)
        {
            var righe = db.Set<MacchineScuderie>().Where(x => x.IdMacchina == idMacchina).ToList();
            var giusta = righe.FirstOrDefault(x => x.IdScuderia == idScuderia);
            db.Set<MacchineScuderie>().RemoveRange(righe.Where(x => x != giusta));
            if (giusta == null)
                db.Set<MacchineScuderie>().Add(new MacchineScuderie { Id = Guid.NewGuid(), IdMacchina = idMacchina, IdScuderia = idScuderia });
        }
    }
}