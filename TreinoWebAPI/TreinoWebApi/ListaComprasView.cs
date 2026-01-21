using System.ComponentModel.DataAnnotations;

namespace TreinoWebApi;

public class ListaComprasView
{
    [Required(ErrorMessage = "O nome da lista de compras é obrigatório.")]
    public required string Nome { get; set; }

    public DateTime DataPrevistaCompra { get; set; }
    public DateTime DataCompraRealizada { get; set; }
    public bool Finalizada { get; set; } = false;
    public decimal? ValorMaximo { get; set; } = null;
    public decimal? ValorTotalGasto { get; set; } = null;
    public string? Observacoes { get; set; } = null;
    public List<ItemView> Itens { get; set; } = [];
}
