using System.ComponentModel.DataAnnotations;

namespace CinemaManagerYacin.Models.Cinema;

public partial class Producer
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Nationality { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Email { get; set; } = null!;

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
