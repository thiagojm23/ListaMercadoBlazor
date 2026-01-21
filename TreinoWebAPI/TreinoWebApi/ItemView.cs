using System.ComponentModel.DataAnnotations;

namespace TreinoWebApi;

public class ItemView
{
    [Required(ErrorMessage = "O nome do item é obrigatório.")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "A quantidade do item é obrigatória.")]
    public required int Quantidade { get; set; }

    public bool Comprado { get; set; } = false;
    public decimal? ValorMaximo { get; set; } = null;
}