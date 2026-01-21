using Microsoft.AspNetCore.Components;
using TreinoWebApp.Components.Models;

namespace TreinoWebApp.Components.Pages;

public partial class AdicionarProduto : ComponentBase
{
    private bool _continuarAdicionando;
    private bool _erro;
    private bool _salvando;
    private bool _sucessoSalvar;

    [Parameter] public int ListaId { get; set; }

    [Inject] public required IHttpClientFactory HttpClientFactory { get; set; }

    [Inject] public required NavigationManager NavigationManager { get; set; }

    private ItemFormModel NovoItem { get; set; } = new();

    private async Task SalvarNovoItem()
    {
        _continuarAdicionando = false;
        await SalvarItem();

        if (_sucessoSalvar) NavigationManager.NavigateTo($"/detalhes/{ListaId}");
    }

    private async Task AdicionarEContinuar()
    {
        _continuarAdicionando = true;
        await SalvarItem();

        if (_sucessoSalvar) NovoItem = new ItemFormModel();
    }

    private async Task SalvarItem()
    {
        try
        {
            _salvando = true;
            _erro = false;
            _sucessoSalvar = false;

            var item = new ItemModel
            {
                Nome = NovoItem.Nome,
                Quantidade = NovoItem.Quantidade,
                ValorMaximo = NovoItem.ValorMaximo,
                Comprado = false
            };

            var httpClient = HttpClientFactory.CreateClient("TreinoWebApi");

            var response = await httpClient.PostAsJsonAsync($"listaCompras/adicionarItem/{ListaId}", item);

            if (response.IsSuccessStatusCode)
                _sucessoSalvar = true;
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