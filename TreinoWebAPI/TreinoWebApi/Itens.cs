namespace TreinoWebApi;

public class Item
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public int Quantidade { get; set; }
    public bool Comprado { get; set; }
    public decimal? ValorMaximo { get; set; }
    public int ListaComprasId { get; set; }
}