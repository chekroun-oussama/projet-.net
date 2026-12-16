using HelloApi.Models;
using HelloApi.Services;

namespace HelloApi.Tests;

public class CalculMoyennesTests
{
    private readonly List<Matiere> matieres =
    [
        new() { Id = 1, Nom = "Maths", Coefficient = 3 },
        new() { Id = 2, Nom = "Anglais", Coefficient = 1 }
    ];

    private static Note NouvelleNote(int etudiant, int matiere, double valeur) =>
        new() { EtudiantId = etudiant, MatiereId = matiere, Valeur = valeur };

    [Fact]
    public void Moyenne_sans_note_est_null()
    {
        Assert.Null(CalculMoyennes.Moyenne([]));
    }

    [Fact]
    public void Moyenne_generale_tient_compte_des_coefficients()
    {
        List<Note> notes = [NouvelleNote(1, 1, 10), NouvelleNote(1, 1, 14), NouvelleNote(1, 2, 16)];

        var generale = CalculMoyennes.Generale(CalculMoyennes.ParMatiere(notes, matieres));

        Assert.Equal(13, generale); // (12 x 3 + 16 x 1) / 4
    }

    [Fact]
    public void Classement_gere_les_ex_aequo_et_les_etudiants_sans_note()
    {
        List<Etudiant> etudiants =
        [
            new() { Id = 1, Nom = "A" }, new() { Id = 2, Nom = "B" },
            new() { Id = 3, Nom = "C" }, new() { Id = 4, Nom = "D" },
            new() { Id = 5, Nom = "Sans note" }
        ];
        List<Note> notes =
        [
            NouvelleNote(1, 1, 18), NouvelleNote(2, 1, 15),
            NouvelleNote(3, 1, 15), NouvelleNote(4, 1, 10)
        ];

        var classement = CalculMoyennes.Classement(etudiants, notes, matieres);

        Assert.Equal([1, 2, 2, 4], classement.Select(l => l.Rang));
        Assert.DoesNotContain(classement, l => l.EtudiantId == 5);
    }
}
