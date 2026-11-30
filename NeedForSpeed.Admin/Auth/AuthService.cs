using Microsoft.EntityFrameworkCore;
using NeedForSpeed.Admin.Models;
using System.Security.Cryptography;


namespace NeedForSpeed.Admin.Auth
{
    public record SessionUser(Guid Id, string Username, string Ruolo);

    public record AuthResult(bool Ok, string? Error = null, SessionUser? User = null);

    public class AuthService
    {
        public const string RuoloAdmin = "Admin";
        public const string RuoloUtente = "Utente";

        private const string Prefix = "PBKDF2";
        private const int Iterations = 600_000;
        private const int MinPasswordLength = 6;

        private readonly IDbContextFactory<MainDbContext> _dbFactory;

        public AuthService(IDbContextFactory<MainDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Pagina di destinazione in base al ruolo
        public static string GetHomeUrl(string? ruolo) =>
            ruolo == RuoloAdmin ? "/admin" : "/user";

        // Registrazione: il ruolo è SEMPRE "Utente", non arriva mai dal client
        public async Task<AuthResult> RegisterAsync(string username, string password)
        {
            username = (username ?? "").Trim();

            if (username.Length == 0)
                return new AuthResult(false, "Username obbligatorio.");
            if ((password ?? "").Length < MinPasswordLength)
                return new AuthResult(false, $"La password deve avere almeno {MinPasswordLength} caratteri.");

            await using var db = await _dbFactory.CreateDbContextAsync();

            if (await db.Utenti.AnyAsync(u => u.Username == username))
                return new AuthResult(false, "Username già in uso. Scegline un altro.");

            var user = new Utenti
            {
                Id = Guid.NewGuid(),
                Username = username,
                Password_hash = HashPassword(password!),
                Ruolo = RuoloUtente
            };

            try
            {
                db.Utenti.Add(user);
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Es. due registrazioni simultanee con lo stesso username (indice univoco)
                return new AuthResult(false, "Username già in uso o errore nel salvataggio.");
            }

            return new AuthResult(true, null, new SessionUser(user.Id, user.Username, user.Ruolo));
        }

        // Login: ritorna sempre lo stesso errore generico, senza dire se esiste lo username
        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            username = (username ?? "").Trim();
            const string generic = "Username o password non corretti.";

            await using var db = await _dbFactory.CreateDbContextAsync();

            var user = await db.Utenti.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || string.IsNullOrEmpty(user.Password_hash))
                return new AuthResult(false, generic);

            if (!VerifyPassword(password ?? "", user.Password_hash, out bool legacy))
                return new AuthResult(false, generic);

            // Utente creato dal pannello admin con password in chiaro: la converto in hash
            if (legacy)
            {
                user.Password_hash = HashPassword(password!);
                await db.SaveChangesAsync();
            }

            return new AuthResult(true, null, new SessionUser(user.Id, user.Username, user.Ruolo));
        }

        // Formato: PBKDF2$iterazioni$salt(base64)$hash(base64)
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string stored, out bool legacy)
        {
            legacy = false;
            var parts = stored.Split('$');

            if (parts.Length == 4 && parts[0] == Prefix && int.TryParse(parts[1], out int iterations))
            {
                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expected = Convert.FromBase64String(parts[3]);
                    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            // Compatibilità: password salvata in chiaro dalla pagina Utenti_Dettaglio
            legacy = true;
            return CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.UTF8.GetBytes(password),
                System.Text.Encoding.UTF8.GetBytes(stored));
        }
    }
}
