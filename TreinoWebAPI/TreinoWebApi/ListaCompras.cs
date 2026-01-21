namespace TreinoWebApi;

public class ListaCompras
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public DateTime DataPrevistaCompra { get; set; }
    public DateTime DataCompraRealizada { get; set; }
    public bool Finalizada { get; set; }
    public decimal? ValorMaximo { get; set; }
    public decimal? ValorTotalGasto { get; set; }
    public string? Observacoes { get; set; }
    public List<Item> Itens { get; set; } = [];
}