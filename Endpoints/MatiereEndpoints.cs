using HelloApi.Data;
using HelloApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Endpoints;

public static class MatiereEndpoints
{
    public static void MapMatieres(this WebApplication app)
    {
        app.MapGet("/matieres", async (AppDbContext db) =>
            await db.Matieres.OrderBy(m => m.Nom).ToListAsync());

        app.MapPost("/matieres", async (Matiere matiere, AppDbContext db) =>
        {
            if (Validation.Erreur(matiere) is string erreur)
                return Results.BadRequest(erreur);
            if (await db.Matieres.AnyAsync(m => m.Nom == matiere.Nom))
                return Results.Conflict("Cette matière existe déjà.");

            matiere.Id = 0;
            db.Matieres.Add(matiere);
            await db.SaveChangesAsync();
            return Results.Created($"/matieres/{matiere.Id}", matiere);
        });

        app.MapPut("/matieres/{id}", async (int id, Matiere donnees, AppDbContext db) =>
        {
            var matiere = await db.Matieres.FindAsync(id);
            if (matiere is null)
                return Results.NotFound();
            if (Validation.Erreur(donnees) is string erreur)
                return Results.BadRequest(erreur);
            if (await db.Matieres.AnyAsync(m => m.Nom == donnees.Nom && m.Id != id))
                return Results.Conflict("Cette matière existe déjà.");

            matiere.Nom = donnees.Nom;
            matiere.Coefficient = donnees.Coefficient;
            await db.SaveChangesAsync();
            return Results.Ok(matiere);
        });

        app.MapDelete("/matieres/{id}", async (int id, AppDbContext db) =>
        {
            var matiere = await db.Matieres.FindAsync(id);
            if (matiere is null)
                return Results.NotFound();

            db.Matieres.Remove(matiere);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
