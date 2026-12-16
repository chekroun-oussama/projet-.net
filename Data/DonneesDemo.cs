using HelloApi.Models;

namespace HelloApi.Data;

public static class DonneesDemo
{
    public static void Ajouter(AppDbContext db)
    {
        // Ne rien faire si la base contient déjà des données
        if (db.Etudiants.Any() || db.Matieres.Any())
            return;

        List<Etudiant> etudiants =
        [
            new() { Matricule = "E001", Nom = "Alami", Prenom = "Sara" },
            new() { Matricule = "E002", Nom = "Bennani", Prenom = "Youssef" },
            new() { Matricule = "E003", Nom = "Chraibi", Prenom = "Lina" }
        ];
        List<Matiere> matieres =
        [
            new() { Nom = "Mathématiques", Coefficient = 3 },
            new() { Nom = "Programmation .NET", Coefficient = 4 },
            new() { Nom = "Anglais", Coefficient = 2 }
        ];
        db.Etudiants.AddRange(etudiants);
        db.Matieres.AddRange(matieres);
        db.SaveChanges(); // la base attribue les identifiants

        // Une ligne par étudiant, une colonne par matière
        double[][] valeurs =
        [
            [15, 17, 14],
            [12, 14, 16],
            [18, 13, 11]
        ];

        for (int i = 0; i < etudiants.Count; i++)
            for (int j = 0; j < matieres.Count; j++)
                db.Notes.Add(new Note
                {
                    EtudiantId = etudiants[i].Id,
                    MatiereId = matieres[j].Id,
                    Valeur = valeurs[i][j]
                });

        db.SaveChanges();
    }
}
