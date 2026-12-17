using HelloApi.Models;

namespace HelloApi.Services;

public record MoyenneMatiere(int MatiereId, string Matiere, double Coefficient, double Moyenne);

public record LigneClassement(int Rang, int EtudiantId, string Nom, string Prenom, double Moyenne);

public static class CalculMoyennes
{
    // Moyenne d'un tableau de notes (null s'il est vide)
    public static double? Moyenne(double[] valeurs)
    {
        if (valeurs.Length == 0)
            return null;

        return Math.Round(valeurs.Average(), 2);
    }

    // Moyenne de chaque matière à partir des notes d'un étudiant
    public static List<MoyenneMatiere> ParMatiere(List<Note> notes, List<Matiere> matieres)
    {
        var resultat = new List<MoyenneMatiere>();

        // one group of notes for each subject
        foreach (var groupe in notes.GroupBy(n => n.MatiereId))
        {
            // find the subject of this group
            var matiere = matieres.First(m => m.Id == groupe.Key);

            // average of the notes in this group
            double moyenne = groupe.Average(n => n.Valeur);

            resultat.Add(new MoyenneMatiere(matiere.Id, matiere.Nom, matiere.Coefficient, moyenne));
        }

        // sort by subject name
        return resultat.OrderBy(m => m.Matiere).ToList();
    }

    // Moyenne générale pondérée par les coefficients
    public static double? Generale(List<MoyenneMatiere> moyennes)
    {
        if (moyennes.Count == 0)
            return null;

        var total = moyennes.Sum(m => m.Moyenne * m.Coefficient);
        var coefficients = moyennes.Sum(m => m.Coefficient);
        return Math.Round(total / coefficients, 2);
    }

    // Classement par moyenne décroissante, les ex aequo ont le même rang
    public static List<LigneClassement> Classement(
        List<Etudiant> etudiants, List<Note> notes, List<Matiere> matieres)
    {
        var resultats = etudiants
            .Select(e => new
            {
                Etudiant = e,
                Moyenne = Generale(ParMatiere(notes.Where(n => n.EtudiantId == e.Id).ToList(), matieres))
            })
            .Where(r => r.Moyenne != null) // les étudiants sans note sont exclus
            .OrderByDescending(r => r.Moyenne)
            .ThenBy(r => r.Etudiant.Nom)
            .ToList();

        return resultats
            .Select(r => new LigneClassement(
                // rang = 1 + nombre d'étudiants qui ont une meilleure moyenne
                1 + resultats.Count(autre => autre.Moyenne > r.Moyenne),
                r.Etudiant.Id,
                r.Etudiant.Nom,
                r.Etudiant.Prenom,
                r.Moyenne!.Value))
            .ToList();
    }
}
