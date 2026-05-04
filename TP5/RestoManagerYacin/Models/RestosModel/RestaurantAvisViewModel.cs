namespace RestoManagerYacin.Models.RestosModel;

public class RestaurantAvisViewModel
{
    public string NomResto { get; set; } = null!;

    public string NomPersonne { get; set; } = null!;

    public int Note { get; set; }

    public string? Commentaire { get; set; }
}
