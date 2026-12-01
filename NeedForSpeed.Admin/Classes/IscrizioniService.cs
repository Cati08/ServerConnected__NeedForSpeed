using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;

namespace NeedForSpeed.Admin.Classes
{
    public record IscrizioneResult(bool Ok, string Message);

    /// <summary>Esito della verifica di partecipazione (pagina Simulazione).</summary>
    public record PartecipazioneResult(bool PuoAvviare, string Message);

    /// <summary>
    /// Gestione delle richieste di iscrizione ai campionati.
    ///  - Una riga in <see cref="RichiesteUtenti"/> = richiesta IN ATTESA di approvazione.
    ///  - <see cref="RichiesteUtenti.Esito"/>: null = in attesa, true = accettata, false = rifiutata.
    ///  - Approvazione: Esito = true (e, se c'è un campionato, vengono create le iscrizioni in <see cref="MacchineCampionati"/>).
    ///  - Rifiuto: Esito = false, nessuna iscrizione.
    ///  - Le richieste non vengono eliminate: l'esito resta visibile all'amministratore.
    /// La gara/campionato si può avviare solo se TUTTE le macchine scelte hanno una richiesta accettata.
    /// </summary>
    public class IscrizioniService
    {
        private readonly IDbContextFactory<MainDbContext> _dbFactory;
        private readonly ILogger<IscrizioniService> _logger;

        public IscrizioniService(IDbContextFactory<MainDbContext> dbFactory, ILogger<IscrizioniService> logger)
        {
            _dbFactory = dbFactory;
            _logger = logger;
        }

        private const string ErroreGenerico = "Errore imprevisto. Contattare un amministratore!";

        /// <summary>1. L'utente invia una richiesta di iscrizione (stato: in attesa).</summary>
        public async Task<IscrizioneResult> InviaRichiestaAsync(Guid idUtente, Guid idMacchina, Guid idCampionato)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                if (!await db.Set<Campionati>().AnyAsync(x => x.Id == idCampionato))
                    return new(false, "Campionato non trovato.");

                if (!await db.Set<Macchine>().AnyAsync(x => x.Id == idMacchina))
                    return new(false, "Macchina non trovata.");

                if (await db.Set<MacchineCampionati>().AnyAsync(x => x.IdCampionato == idCampionato && x.IdMacchina == idMacchina))
                    return new(false, "Questa macchina è già iscritta al campionato.");

                var esistente = await db.Set<RichiesteUtenti>().FirstOrDefaultAsync(x =>
                    x.IdUtente == idUtente && x.IdMacchina == idMacchina && x.IdCampionato == idCampionato);

                if (esistente != null)
                {
                    if (esistente.Esito == null)
                        return new(false, "Hai già inviato una richiesta per questa macchina: è in attesa di approvazione.");

                    if (esistente.Esito == true)
                        return new(false, "La richiesta per questa macchina è già stata accettata.");

                    // Rifiutata in precedenza: la richiesta viene ripresentata
                    esistente.Esito = null;
                    esistente.DataRichiesta = DateTime.Now;
                    await db.SaveChangesAsync();
                    return new(true, "Richiesta inviata di nuovo: è in attesa di approvazione da parte dell'amministratore.");
                }

                db.Set<RichiesteUtenti>().Add(new RichiesteUtenti
                {
                    Id = Guid.NewGuid(),
                    IdUtente = idUtente,
                    IdMacchina = idMacchina,
                    IdCampionato = idCampionato,
                    DataRichiesta = DateTime.Now
                });

                await db.SaveChangesAsync();
                return new(true, "Richiesta inviata: è in attesa di approvazione da parte dell'amministratore.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore nell'invio della richiesta di iscrizione");
                return new(false, ErroreGenerico);
            }
        }

        /// <summary>3a. L'amministratore ACCETTA: Esito = true e, per i campionati, crea le iscrizioni.</summary>
        public async Task<IscrizioneResult> AccettaRichiestaAsync(Guid idRichiesta)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                var richiesta = await db.Set<RichiesteUtenti>().FirstOrDefaultAsync(x => x.Id == idRichiesta);
                if (richiesta == null)
                    return new(false, "La richiesta non esiste più (forse è già stata gestita).");

                if (richiesta.Esito != null)
                    return new(false, "La richiesta è già stata gestita.");

                // Gara singola (nessun campionato): basta registrare l'esito
                if (!richiesta.IdCampionato.HasValue)
                {
                    richiesta.Esito = true;
                    await db.SaveChangesAsync();
                    return new(true, "Richiesta accettata: l'utente può avviare la gara.");
                }

                var idCamp = richiesta.IdCampionato.Value;

                var campionato = await db.Set<Campionati>()
                    .AsNoTracking()
                    .Include(x => x.CampionatiPiste)
                    .FirstOrDefaultAsync(x => x.Id == idCamp);

                if (campionato == null)
                    return new(false, "Il campionato della richiesta non esiste più.");

                // Come in Simulazione: serve una riga in MacchineCampionati per ogni data di pista
                // (FK_MacchinePiste_Iscrizione). Senza piste uso la data di inizio del campionato.
                var date = campionato.CampionatiPiste
                    .Select(x => x.DataInizio.Date)
                    .Distinct()
                    .ToList();

                if (date.Count == 0)
                    date.Add(campionato.DataInizio.Date);

                var presenti = (await db.Set<MacchineCampionati>()
                        .AsNoTracking()
                        .Where(x => x.IdCampionato == idCamp && x.IdMacchina == richiesta.IdMacchina)
                        .Select(x => x.DataInizio)
                        .ToListAsync())
                    .Select(x => x.Date)
                    .ToHashSet();

                foreach (var data in date.Where(d => !presenti.Contains(d)))
                {
                    db.Set<MacchineCampionati>().Add(new MacchineCampionati
                    {
                        Id = Guid.NewGuid(),
                        IdCampionato = idCamp,
                        IdMacchina = richiesta.IdMacchina,
                        DataInizio = data
                    });
                }

                // Iscrizioni ed esito della richiesta nello stesso SaveChanges (atomico)
                richiesta.Esito = true;
                await db.SaveChangesAsync();

                return new(true, "Richiesta accettata: la macchina è ora iscritta al campionato.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore nell'accettazione della richiesta {Id}", idRichiesta);
                return new(false, ErroreGenerico);
            }
        }

        /// <summary>3b. L'amministratore RIFIUTA: Esito = false, nessuna iscrizione.</summary>
        public async Task<IscrizioneResult> RifiutaRichiestaAsync(Guid idRichiesta)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                var richiesta = await db.Set<RichiesteUtenti>().FirstOrDefaultAsync(x => x.Id == idRichiesta);
                if (richiesta == null)
                    return new(false, "La richiesta non esiste più (forse è già stata gestita).");

                if (richiesta.Esito != null)
                    return new(false, "La richiesta è già stata gestita.");

                richiesta.Esito = false;
                await db.SaveChangesAsync();

                return new(true, "Richiesta rifiutata.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore nel rifiuto della richiesta {Id}", idRichiesta);
                return new(false, ErroreGenerico);
            }
        }

        /// <summary>
        /// Simulazione: verifica se le macchine scelte sono state approvate dall'amministratore.
        /// Per ogni macchina senza richiesta ne viene inviata una (in attesa).
        /// <paramref name="idCampionato"/> = null per la gara singola.
        /// </summary>
        public async Task<PartecipazioneResult> RichiediPartecipazioneAsync(Guid idUtente, IEnumerable<Guid> idMacchine, Guid? idCampionato)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();

                var ids = idMacchine.Distinct().ToList();

                var richieste = await db.Set<RichiesteUtenti>()
                    .Where(x => x.IdUtente == idUtente && x.IdCampionato == idCampionato && ids.Contains(x.IdMacchina))
                    .ToListAsync();

                var nuove = 0;
                foreach (var idMacchina in ids.Where(id => richieste.All(r => r.IdMacchina != id)))
                {
                    var r = new RichiesteUtenti
                    {
                        Id = Guid.NewGuid(),
                        IdUtente = idUtente,
                        IdMacchina = idMacchina,
                        IdCampionato = idCampionato,
                        DataRichiesta = DateTime.Now
                    };
                    db.Set<RichiesteUtenti>().Add(r);
                    richieste.Add(r);
                    nuove++;
                }

                if (nuove > 0)
                    await db.SaveChangesAsync();

                var rifiutate = richieste.Where(x => x.Esito == false).Select(x => x.IdMacchina).ToList();
                var inAttesa = richieste.Count(x => x.Esito == null);

                if (rifiutate.Count > 0)
                {
                    var nomi = await db.Set<Macchine>().AsNoTracking()
                        .Where(x => rifiutate.Contains(x.Id))
                        .Select(x => x.Nome)
                        .ToListAsync();

                    return new(false, "L'amministratore ha rifiutato la partecipazione di: " + string.Join(", ", nomi.OrderBy(x => x))
                        + ". Deseleziona queste macchine per continuare.");
                }

                if (inAttesa > 0)
                {
                    return new(false, nuove > 0
                        ? $"Richiesta di partecipazione inviata all'amministratore per {nuove} macchine ({inAttesa} in attesa in totale): attendi l'approvazione prima di avviare."
                        : $"{inAttesa} richieste di partecipazione sono ancora in attesa di approvazione dell'amministratore: riprova più tardi.");
                }

                return new(true, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore nella richiesta di partecipazione");
                return new(false, ErroreGenerico);
            }
        }

        /// <summary>2. Numero di richieste in attesa (per l'avviso all'amministratore).</summary>
        public async Task<int> ContaInAttesaAsync()
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync();
                return await db.Set<RichiesteUtenti>().CountAsync(x => x.Esito == null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errore nel conteggio delle richieste in attesa");
                return 0;
            }
        }
    }
}
