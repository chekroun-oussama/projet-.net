using System.ComponentModel.DataAnnotations;

namespace HelloApi.Endpoints;

public static class Validation
{
    // Vérifie les attributs [Required] et [Range] du modèle
    public static string? Erreur(object objet)
    {
        List<ValidationResult> resultats = [];
        Validator.TryValidateObject(objet, new ValidationContext(objet), resultats, true);
        return resultats.FirstOrDefault()?.ErrorMessage;
    }
}
