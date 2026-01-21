using Microsoft.AspNetCore.Components;
using TreinoWebApp.Components.Models;

namespace TreinoWebApp.Components.Pages;

public partial class Detalhes : ComponentBase
{
    private bool _carregando = true;
    private bool _erro;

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

    private void EditarLista()
    {
        NavigationManager.NavigateTo($"/editar/{Id}");
    }

    private void AdicionarProduto()
    {
        NavigationManager.NavigateTo($"/adicionar-item/{Id}");
    }
}