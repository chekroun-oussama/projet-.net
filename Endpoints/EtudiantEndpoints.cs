using HelloApi.Data;
using HelloApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Endpoints;

public static class EtudiantEndpoints
{
    public static void MapEtudiants(this WebApplication app)
    {
        // Sans ?page : toute la liste (listes déroulantes). Avec ?page=1&taille=10 : une page.
        app.MapGet("/etudiants", async (int? page, AppDbContext db, int taille = 10) =>
        {
            var requete = db.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Id);

            if (page is null)
                return Results.Ok(await requete.ToListAsync());
            if (Pagination.Erreur(page.Value, taille) is string erreur)
                return Results.BadRequest(erreur);

            return Results.Ok(await Pagination.PaginerAsync(requete, page.Value, taille));
        });

        app.MapGet("/etudiants/{id}", async (int id, AppDbContext db) =>
        {
            var etudiant = await db.Etudiants.FindAsync(id);

            if (etudiant != null)
                return Results.Ok(etudiant);

            return Results.NotFound();
        });

        app.MapPost("/etudiants", async (Etudiant etudiant, AppDbContext db) =>
        {
            if (Validation.Erreur(etudiant) is string erreur)
                return Results.BadRequest(erreur);
            if (await db.Etudiants.AnyAsync(e => e.Matricule == etudiant.Matricule))
                return Results.Conflict("Ce matricule existe déjà.");

            etudiant.Id = 0; // l'identifiant est choisi par la base
            db.Etudiants.Add(etudiant);
            await db.SaveChangesAsync();
            return Results.Created($"/etudiants/{etudiant.Id}", etudiant);
        });

        app.MapPut("/etudiants/{id}", async (int id, Etudiant donnees, AppDbContext db) =>
        {
            var etudiant = await db.Etudiants.FindAsync(id);
            if (etudiant is null)
                return Results.NotFound();
            if (Validation.Erreur(donnees) is string erreur)
                return Results.BadRequest(erreur);
            if (await db.Etudiants.AnyAsync(e => e.Matricule == donnees.Matricule && e.Id != id))
                return Results.Conflict("Ce matricule existe déjà.");

            etudiant.Matricule = donnees.Matricule;
            etudiant.Nom = donnees.Nom;
            etudiant.Prenom = donnees.Prenom;
            await db.SaveChangesAsync();
            return Results.Ok(etudiant);
        });

        app.MapDelete("/etudiants/{id}", async (int id, AppDbContext db) =>
        {
            var etudiant = await db.Etudiants.FindAsync(id);
            if (etudiant is null)
                return Results.NotFound();

            db.Etudiants.Remove(etudiant);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
