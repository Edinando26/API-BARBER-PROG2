using BarbeariaApi.Data;
using BarbeariaApi.Models;

namespace BarbeariaApi.Endpoints;

/// <summary>
/// Rotas CRUD para os clientes (/clientes).
/// </summary>
public static class ClientesEndpoints
{
    public static void MapClientesEndpoints(this WebApplication app)
    {
        // GET /clientes ou GET /clientes?nome=joao
        app.MapGet("/clientes", (string? nome) =>
        {
            if (string.IsNullOrWhiteSpace(nome))
                return Results.Ok(BarbeariaDados.Clientes);

            var filtrados = BarbeariaDados.Clientes.Where(c =>
                c.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase));

            return Results.Ok(filtrados);
        });

        app.MapGet("/clientes/{id:int}", (int id) =>
        {
            var cliente = BarbeariaDados.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente is null)
                return Results.NotFound(new { mensagem = "Cliente não encontrado." });

            return Results.Ok(cliente);
        });

        app.MapPost("/clientes", (Cliente novo) =>
        {
            var erro = ValidarCliente(novo);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            novo.Id = BarbeariaDados.ProximoId(BarbeariaDados.Clientes, c => c.Id);
            BarbeariaDados.Clientes.Add(novo);

            return Results.Created($"/clientes/{novo.Id}", novo);
        });

        app.MapPut("/clientes/{id:int}", (int id, Cliente dados) =>
        {
            var cliente = BarbeariaDados.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente is null)
                return Results.NotFound(new { mensagem = "Cliente não encontrado." });

            var erro = ValidarCliente(dados);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            cliente.Nome = dados.Nome;
            cliente.Telefone = dados.Telefone;

            return Results.Ok(cliente);
        });

        app.MapDelete("/clientes/{id:int}", (int id) =>
        {
            var cliente = BarbeariaDados.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente is null)
                return Results.NotFound(new { mensagem = "Cliente não encontrado." });

            BarbeariaDados.Clientes.Remove(cliente);
            return Results.NoContent();
        });
    }

    private static string? ValidarCliente(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nome))
            return "Nome do cliente é obrigatório.";
        if (string.IsNullOrWhiteSpace(cliente.Telefone))
            return "Telefone do cliente é obrigatório.";

        return null;
    }
}
