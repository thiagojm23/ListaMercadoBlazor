using Microsoft.AspNetCore.Components;
using TreinoWebApp.Components.Models;

namespace TreinoWebApp.Components.Pages;

public partial class Editar : ComponentBase
{
    private bool _carregando = true;
    private bool _erro;
    private bool _salvando;
    private bool _sucessoSalvar;

    [Parameter] public int Id { get; set; }

    [Inject] public required IHttpClientFactory HttpClientFactory { get; set; }

    [Inject] public required NavigationManager NavigationManager { get; set; }

    private ListaMercadoModel? Lista { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var httpClient = HttpClientFactory.CreateClient("TreinoWebApi");

            var response = await httpClient.GetAsync($"listasCompras/{Id}");

            if (response.IsSuccessStatusCode)
                Lista = await response.Content.ReadFromJsonAsync<ListaMercadoModel>();
            else
                _erro = true;
        }
        catch
        {
            _erro = true;
        }
        finally
        {
            _carregando = false;
        }
    }

    private async Task SalvarAlteracoes()
    {
        if (Lista is null) return;

        try
        {
            _salvando = true;
            _sucessoSalvar = false;

            var httpClient = HttpClientFactory.CreateClient("TreinoWebApi");

            var response = await httpClient.PostAsJsonAsync($"listaCompras/editar/{Id}", Lista);

            if (response.IsSuccessStatusCode)
            {
                _sucessoSalvar = true;
                await Task.Delay(3000);
                NavigationManager.NavigateTo("/");
            }
            else
            {
                _erro = true;
            }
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

    private void AdicionarProdutoRapido()
    {
        NavigationManager.NavigateTo($"/adicionar-item/{Id}");
    }

    private void RemoverItem(ItemModel item)
    {
        Lista?.Itens.Remove(item);
    }
}