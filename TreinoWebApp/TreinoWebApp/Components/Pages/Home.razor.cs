using Microsoft.AspNetCore.Components;
using TreinoWebApp.Components.Models;

namespace TreinoWebApp.Components.Pages;

public partial class Home : ComponentBase
{
    private bool _carregando = true;
    private bool _erro;

    [Inject] public required IHttpClientFactory HttpClientFactory { get; set; }

    [Inject] public required NavigationManager NavigationManager { get; set; }

    private List<ListaMercadoModel?> Listas { get; set; } = [];

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var httpClient = HttpClientFactory.CreateClient("TreinoWebApi");

            var response = await httpClient.GetAsync("listasCompras/obterTodas");

            if (response.IsSuccessStatusCode)
            {
                var listas = await response.Content.ReadFromJsonAsync<List<ListaMercadoModel?>>();
                if (listas is not null) Listas = listas;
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
            _carregando = false;
        }
    }

    private void VerDetalhes(int listaId)
    {
        NavigationManager.NavigateTo($"/detalhes/{listaId}");
    }

    private void EditarLista(int listaId)
    {
        NavigationManager.NavigateTo($"/editar/{listaId}");
    }

    private void CriarNovaLista()
    {
        NavigationManager.NavigateTo("/criar", false);
    }
}