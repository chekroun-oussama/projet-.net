using System.ComponentModel.DataAnnotations;

namespace HelloApi.Models;

public class Note
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public int MatiereId { get; set; }

    [Range(0, 20)]
    public double Valeur { get; set; }

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}
