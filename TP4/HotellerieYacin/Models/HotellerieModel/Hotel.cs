using System.ComponentModel.DataAnnotations;

namespace HotellerieYacin.Models.HotellerieModel;

public class Hotel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 20 caractères.")]
    public string Nom { get; set; } = null!;

    [Range(1, 5, ErrorMessage = "Le nombre d'étoiles doit être compris entre 1 et 5.")]
    public int Etoiles { get; set; }

    [Required(ErrorMessage = "La ville est obligatoire.")]
    public string Ville { get; set; } = null!;

    [Required(ErrorMessage = "Le site web est obligatoire.")]
    [Url(ErrorMessage = "Le site web doit être une URL valide.")]
    [Display(Name = "Site Web")]
    public string SiteWeb { get; set; } = null!;

    public string? Tel { get; set; }

    [Required]
    public string Pays { get; set; } = "Tunisie";

    public virtual ICollection<Appreciation>? Appreciations { get; set; } = new List<Appreciation>();
}
