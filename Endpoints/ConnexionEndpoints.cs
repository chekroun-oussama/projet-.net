using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;

namespace HelloApi.Endpoints;

public record Identifiants(string NomUtilisateur, string MotDePasse);

public static class ConnexionEndpoints
{
    public static void MapConnexion(this WebApplication app)
    {
        // Vérifie les identifiants et renvoie un jeton (accessToken)
        app.MapPost("/login", (Identifiants identifiants, IConfiguration config) =>
        {
            string? nom = config["Utilisateur:NomUtilisateur"];
            string? motDePasse = config["Utilisateur:MotDePasse"];

            if (nom is null || motDePasse is null
                || identifiants.NomUtilisateur != nom || identifiants.MotDePasse != motDePasse)
                return Results.Unauthorized();

            var identite = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, nom)], BearerTokenDefaults.AuthenticationScheme);
            return Results.SignIn(new ClaimsPrincipal(identite),
                authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
        }).AllowAnonymous();

        // Renvoie le nom de l'utilisateur connecté
        app.MapGet("/moi", (ClaimsPrincipal utilisateur) => new { nom = utilisateur.Identity?.Name });
    }
}
