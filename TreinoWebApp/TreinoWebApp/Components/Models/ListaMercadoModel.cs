namespace TreinoWebApp.Components.Models;

public class ListaMercadoModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataPrevistaCompra { get; set; }
    public DateTime DataCompraRealizada { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public bool Finalizada { get; set; } = false;
    public decimal? ValorMaximo { get; set; } = null;
    public decimal? ValorTotalGasto { get; set; } = null;
    public string Observacoes { get; set; } = string.Empty;
    public List<ItemModel> Itens { get; set; } = [];
}
