using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models;

public class Etudiant
{
    public int Id { get; set; }

    [Required]
    public string Matricule { get; set; } = "";

    [Required]
    public string Nom { get; set; } = "";

    [Required]
    public string Prenom { get; set; } = "";
}
