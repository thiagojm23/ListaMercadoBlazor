using Microsoft.EntityFrameworkCore;
using TreinoWebApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseHttpsRedirection();

app.MapGet(
    "/produtos/obterTodos",
    async (AppDbContext db) => await db.ListasCompras.Include(lc => lc.Itens).ToListAsync()
);

app.MapGet(
    "/listasCompras/obterTodas",
    async (AppDbContext db) => await db.ListasCompras.ToListAsync()
);

app.MapGet(
    "/listasCompras/{id}",
    async (int id, AppDbContext db) =>
    {
        var listaCompras = await db.ListasCompras.FindAsync(id);

        if (listaCompras is null)
            return Results.NotFound();

        var itens = await db.Item.Where(i => i.ListaComprasId == id).ToListAsync();
        listaCompras.Itens = itens;

        return Results.Ok(listaCompras);
    }
);

app.MapGet(
    "/item/{id}",
    async (int id, AppDbContext db) =>
    {
        var produto = await db.Item.FirstOrDefaultAsync(lc => lc.Id == id);

        return produto is not null ? Results.Ok(produto) : Results.NotFound();
    }
);

app.MapPost(
    "/listaCompras/criar",
    async (ListaComprasView view, AppDbContext db) =>
    {
        var listaCompras = new ListaCompras
        {
            Nome = view.Nome,
            DataCriacao = DateTime.Now,
            DataPrevistaCompra = view.DataPrevistaCompra,
            DataCompraRealizada = view.DataCompraRealizada,
            Finalizada = view.Finalizada,
            ValorMaximo = view.ValorMaximo,
            ValorTotalGasto = view.ValorTotalGasto,
            Observacoes = view.Observacoes,
            Itens =
            [
                .. view.Itens.Select(iv => new Item
                {
                    Nome = iv.Nome,
                    Quantidade = iv.Quantidade,
                    Comprado = iv.Comprado,
                    ValorMaximo = iv.ValorMaximo
                })
            ]
        };
        db.ListasCompras.Add(listaCompras);
        await db.SaveChangesAsync();

        return Results.Created($"/listasCompras/{listaCompras.Id}", listaCompras);
    }
);

app.MapPost(
    "/listaCompras/adicionarItem/{listaId}",
    async (int listaId, ItemView itemView, AppDbContext db) =>
    {
        var listaCompras = await db.ListasCompras.FindAsync(listaId);
        if (listaCompras is null)
            return Results.NotFound($"Lista de compras com ID {listaId} não encontrada.");

        var item = new Item
        {
            Nome = itemView.Nome,
            Quantidade = itemView.Quantidade,
            Comprado = itemView.Comprado,
            ValorMaximo = itemView.ValorMaximo,
            ListaComprasId = listaId
        };

        db.Item.Add(item);
        await db.SaveChangesAsync();

        return Results.Created($"/item/{item.Id}", item);
    }
);

app.MapPost(
    "/listaCompras/editar/{id}",
    async (int id, ListaComprasView view, AppDbContext db) =>
    {
        var listaCompras = await db
            .ListasCompras.Include(lc => lc.Itens)
            .FirstOrDefaultAsync(lc => lc.Id == id);
        if (listaCompras is null)
            return Results.NotFound($"Lista de compras com ID {id} não encontrada.");

        listaCompras.Nome = view.Nome;
        listaCompras.DataPrevistaCompra = view.DataPrevistaCompra;
        listaCompras.DataCompraRealizada = view.DataCompraRealizada;
        listaCompras.Finalizada = view.Finalizada;
        listaCompras.ValorMaximo = view.ValorMaximo;
        listaCompras.ValorTotalGasto = view.ValorTotalGasto;
        listaCompras.Observacoes = view.Observacoes;

        listaCompras.Itens.Clear();
        listaCompras.Itens.AddRange(
            view.Itens.Select(iv => new Item
            {
                Nome = iv.Nome,
                Quantidade = iv.Quantidade,
                Comprado = iv.Comprado,
                ValorMaximo = iv.ValorMaximo,
                ListaComprasId = id
            })
        );

        await db.SaveChangesAsync();

        return Results.Ok(listaCompras);
    }
);

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}