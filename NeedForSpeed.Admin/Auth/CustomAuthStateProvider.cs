using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace NeedForSpeed.Admin.Auth
{
    // Tiene l'utente loggato nella sessionStorage del browser (cifrata da ASP.NET).
    // Chiudendo la scheda del browser si viene disconnessi.
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private const string StorageKey = "utente";
        private readonly ProtectedSessionStorage _storage;

        private static readonly AuthenticationState Anonymous =
            new(new ClaimsPrincipal(new ClaimsIdentity()));

        public CustomAuthStateProvider(ProtectedSessionStorage storage)
        {
            _storage = storage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var result = await _storage.GetAsync<SessionUser>(StorageKey);
                if (result.Success && result.Value != null)
                    return new AuthenticationState(CreatePrincipal(result.Value));
            }
            catch
            {
                // JS non disponibile (prerender) o dati non validi: utente anonimo
            }
            return Anonymous;
        }

        public async Task SignInAsync(SessionUser user)
        {
            await _storage.SetAsync(StorageKey, user);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(CreatePrincipal(user))));
        }

        public async Task SignOutAsync()
        {
            await _storage.DeleteAsync(StorageKey);
            NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
        }

        private static ClaimsPrincipal CreatePrincipal(SessionUser user)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Ruolo ?? "")
            }, authenticationType: "SessionAuth");

            return new ClaimsPrincipal(identity);
        }
    }
}
