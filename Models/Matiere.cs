using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models;

public class Matiere
{
    public int Id { get; set; }

    [Required]
    public string Nom { get; set; } = "";

    [Range(0.5, 10)]
    public double Coefficient { get; set; }
}
