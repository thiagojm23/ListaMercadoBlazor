using Microsoft.AspNetCore.Components;
using TreinoWebApp.Components.Models;

namespace TreinoWebApp.Components.Pages;

public partial class Criar : ComponentBase
{
    private bool _erro;
    private bool _salvando;

    [Inject] public required IHttpClientFactory HttpClientFactory { get; set; }

    [Inject] public required NavigationManager NavigationManager { get; set; }

    private ListaMercadoModel NovaLista { get; } = new()
    {
        DataPrevistaCompra = DateTime.Now.AddDays(7)
    };

    private ItemFormModel NovoProduto { get; set; } = new();

    private void AdicionarProdutoNaLista()
    {
        if (string.IsNullOrWhiteSpace(NovoProduto.Nome))
            return;

        var item = new ItemModel
        {
            Nome = NovoProduto.Nome,
            Quantidade = NovoProduto.Quantidade > 0 ? NovoProduto.Quantidade : 1,
            ValorMaximo = NovoProduto.ValorMaximo,
            Comprado = false
        };

        NovaLista.Itens.Add(item);
        NovoProduto = new ItemFormModel();
    }

    private void RemoverProduto(ItemModel item)
    {
        NovaLista.Itens.Remove(item);
    }

    private async Task CriarLista()
    {
        try
        {
            _salvando = true;
            _erro = false;

            var httpClient = HttpClientFactory.CreateClient("TreinoWebApi");

            var response = await httpClient.PostAsJsonAsync("listaCompras/criar", NovaLista);

            if (response.IsSuccessStatusCode)
                NavigationManager.NavigateTo("/");
            else
                _erro = true;
        }
        catch
        {
            _erro = true;
        }
        finally
        {
            _salvando = false;
        }
    }
}