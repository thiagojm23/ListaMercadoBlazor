namespace TreinoWebApp.Components.Models;

public class ItemModel
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required int Quantidade { get; set; }
    public bool Comprado { get; set; } = false;
    public decimal? ValorMaximo
    {
        get => _valorMaximo;
        set => _valorMaximo = value.HasValue ? Math.Round(value.Value, 2) : null;
    }

    private decimal? _valorMaximo = null;
}
