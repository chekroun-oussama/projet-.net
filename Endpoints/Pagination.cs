using Microsoft.EntityFrameworkCore;

namespace HelloApi.Endpoints;

// Une page de résultats : les éléments de la page et de quoi afficher la navigation
public record PageResultat<T>(List<T> Elements, int Total, int Page, int Taille, int NombrePages);

public static class Pagination
{
    public const int TailleMax = 100;

    // Vérifie les paramètres ?page=...&taille=...
    public static string? Erreur(int page, int taille)
    {
        if (page < 1)
            return "La page doit être supérieure ou égale à 1.";
        if (taille < 1 || taille > TailleMax)
            return $"La taille doit être entre 1 et {TailleMax}.";
        return null;
    }

    // Page lue dans la base : Skip et Take deviennent OFFSET et LIMIT en SQL
    public static async Task<PageResultat<T>> PaginerAsync<T>(IQueryable<T> requete, int page, int taille)
    {
        int total = await requete.CountAsync();
        var elements = await requete.Skip((page - 1) * taille).Take(taille).ToListAsync();
        return Creer(elements, total, page, taille);
    }

    // Page d'une liste déjà en mémoire (le classement est calculé en C#)
    public static PageResultat<T> Paginer<T>(List<T> liste, int page, int taille)
    {
        var elements = liste.Skip((page - 1) * taille).Take(taille).ToList();
        return Creer(elements, liste.Count, page, taille);
    }

    private static PageResultat<T> Creer<T>(List<T> elements, int total, int page, int taille) =>
        new(elements, total, page, taille, (int)Math.Ceiling(total / (double)taille));
}
