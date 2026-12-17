using HelloApi.Data;
using HelloApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Endpoints;

public static class NoteEndpoints
{
    public static void MapNotes(this WebApplication app)
    {
        app.MapGet("/etudiants/{id}/notes", async (int id, int? page, AppDbContext db, int taille = 10) =>
        {
            if (await db.Etudiants.FindAsync(id) is null)
                return Results.NotFound();

            var requete = db.Notes.Where(n => n.EtudiantId == id).OrderBy(n => n.Id);

            if (page is null)
                return Results.Ok(await requete.ToListAsync());
            if (Pagination.Erreur(page.Value, taille) is string erreur)
                return Results.BadRequest(erreur);

            return Results.Ok(await Pagination.PaginerAsync(requete, page.Value, taille));
        });

        app.MapPost("/notes", async (Note note, AppDbContext db) =>
        {
            if (Validation.Erreur(note) is string erreur)
                return Results.BadRequest(erreur);
            if (await db.Etudiants.FindAsync(note.EtudiantId) is null)
                return Results.BadRequest("Étudiant introuvable.");
            if (await db.Matieres.FindAsync(note.MatiereId) is null)
                return Results.BadRequest("Matière introuvable.");

            note.Id = 0;
            db.Notes.Add(note);
            await db.SaveChangesAsync();
            return Results.Created($"/notes/{note.Id}", note);
        });

        // On modifie seulement la valeur et la date d'une note
        app.MapPut("/notes/{id}", async (int id, Note donnees, AppDbContext db) =>
        {
            var note = await db.Notes.FindAsync(id);
            if (note is null)
                return Results.NotFound();
            if (Validation.Erreur(donnees) is string erreur)
                return Results.BadRequest(erreur);

            note.Valeur = donnees.Valeur;
            note.Date = donnees.Date;
            await db.SaveChangesAsync();
            return Results.Ok(note);
        });

        app.MapDelete("/notes/{id}", async (int id, AppDbContext db) =>
        {
            var note = await db.Notes.FindAsync(id);
            if (note is null)
                return Results.NotFound();

            db.Notes.Remove(note);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
