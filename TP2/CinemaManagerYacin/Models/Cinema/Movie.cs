using System.ComponentModel.DataAnnotations;

namespace CinemaManagerYacin.Models.Cinema;

public partial class Movie
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Title { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string Genre { get; set; } = null!;

    public int ProducerId { get; set; }

    public virtual Producer? Producer { get; set; }
}
