using System.ComponentModel.DataAnnotations;

namespace HotellerieYacin.Models.HotellerieModel;

public class Appreciation
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Nom Personne")]
    public string NomPers { get; set; } = null!;

    [Required]
    [DataType(DataType.MultilineText)]
    public string Commentaire { get; set; } = null!;

    public int HotelId { get; set; }

    [Required(ErrorMessage = "La note est obligatoire.")]
    [Range(1, 10, ErrorMessage = "La note doit être comprise entre 1 et 10.")]
    public int Note { get; set; } = 5;

    public virtual Hotel? Hotel { get; set; }
}
