namespace RestoManagerYacin.Models.RestosModel;

public class RestaurantMoyenneViewModel
{
    public int CodeResto { get; set; }

    public string NomResto { get; set; } = null!;

    public string Ville { get; set; } = null!;

    public double Moyenne { get; set; }
}
