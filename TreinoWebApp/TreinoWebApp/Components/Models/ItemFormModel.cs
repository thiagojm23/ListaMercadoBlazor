namespace TreinoWebApp.Components.Models;

public class ItemFormModel
{
    public string Nome { get; set; } = string.Empty;
    public int Quantidade { get; set; } = 1;
    public decimal? ValorMaximo { get; set; }
}
