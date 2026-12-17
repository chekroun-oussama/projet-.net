using HelloApi.Data;
using HelloApi.Services;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Endpoints;

public static class ResultatEndpoints
{
    public static void MapResultats(this WebApplication app)
    {
        app.MapGet("/etudiants/{id}/moyenne", async (int id, AppDbContext db) =>
        {
            if (await db.Etudiants.FindAsync(id) is null)
                return Results.NotFound();

            var notes = await db.Notes.Where(n => n.EtudiantId == id).ToListAsync();
            var matieres = await db.Matieres.ToListAsync();
            var parMatiere = CalculMoyennes.ParMatiere(notes, matieres);

            return Results.Ok(new { parMatiere, generale = CalculMoyennes.Generale(parMatiere) });
        });

        app.MapGet("/matieres/{id}/moyenne", async (int id, AppDbContext db) =>
        {
            if (await db.Matieres.FindAsync(id) is null)
                return Results.NotFound();

            double[] valeurs = await db.Notes
                .Where(n => n.MatiereId == id)
                .Select(n => n.Valeur)
                .ToArrayAsync();

            return Results.Ok(new { moyenne = CalculMoyennes.Moyenne(valeurs) });
        });

        // Le classement est calculé sur tous les étudiants (pour les rangs), puis découpé en pages
        app.MapGet("/classement", async (int? page, AppDbContext db, int taille = 10) =>
        {
            var classement = CalculMoyennes.Classement(
                await db.Etudiants.ToListAsync(),
                await db.Notes.ToListAsync(),
                await db.Matieres.ToListAsync());

            if (page is null)
                return Results.Ok(classement);
            if (Pagination.Erreur(page.Value, taille) is string erreur)
                return Results.BadRequest(erreur);

            return Results.Ok(Pagination.Paginer(classement, page.Value, taille));
        });

        // Moyenne de la promotion : moyenne des moyennes générales
        app.MapGet("/promotion/moyenne", async (AppDbContext db) =>
        {
            var classement = CalculMoyennes.Classement(
                await db.Etudiants.ToListAsync(),
                await db.Notes.ToListAsync(),
                await db.Matieres.ToListAsync());

            double[] moyennes = classement.Select(l => l.Moyenne).ToArray();
            return new { moyenne = CalculMoyennes.Moyenne(moyennes) };
        });
    }
}
