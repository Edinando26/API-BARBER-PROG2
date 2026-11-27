using BarbeariaApi.Data;
using BarbeariaApi.Models;

namespace BarbeariaApi.Endpoints;

/// <summary>
/// Rotas CRUD para o catálogo de serviços (/servicos).
/// </summary>
public static class ServicosEndpoints
{
    public static void MapServicosEndpoints(this WebApplication app)
    {
        // GET /servicos ou GET /servicos?nome=corte
        app.MapGet("/servicos", (string? nome) =>
        {
            if (string.IsNullOrWhiteSpace(nome))
                return Results.Ok(BarbeariaDados.Servicos);

            var filtrados = BarbeariaDados.Servicos.Where(s =>
                s.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase));

            return Results.Ok(filtrados);
        });

        app.MapGet("/servicos/{id:int}", (int id) =>
        {
            var servico = BarbeariaDados.Servicos.FirstOrDefault(s => s.Id == id);
            if (servico is null)
                return Results.NotFound(new { mensagem = "Serviço não encontrado." });

            return Results.Ok(servico);
        });

        app.MapPost("/servicos", (Servico novo) =>
        {
            var erro = ValidarServico(novo);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            novo.Id = BarbeariaDados.ProximoId(BarbeariaDados.Servicos, s => s.Id);
            BarbeariaDados.Servicos.Add(novo);

            return Results.Created($"/servicos/{novo.Id}", novo);
        });

        app.MapPut("/servicos/{id:int}", (int id, Servico dados) =>
        {
            var servico = BarbeariaDados.Servicos.FirstOrDefault(s => s.Id == id);
            if (servico is null)
                return Results.NotFound(new { mensagem = "Serviço não encontrado." });

            var erro = ValidarServico(dados);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            servico.Nome = dados.Nome;
            servico.DuracaoMinutos = dados.DuracaoMinutos;
            servico.PrecoTabela = dados.PrecoTabela;

            return Results.Ok(servico);
        });

        app.MapDelete("/servicos/{id:int}", (int id) =>
        {
            var servico = BarbeariaDados.Servicos.FirstOrDefault(s => s.Id == id);
            if (servico is null)
                return Results.NotFound(new { mensagem = "Serviço não encontrado." });

            BarbeariaDados.Servicos.Remove(servico);
            return Results.NoContent();
        });
    }

    private static string? ValidarServico(Servico servico)
    {
        if (string.IsNullOrWhiteSpace(servico.Nome))
            return "Nome do serviço é obrigatório.";
        if (servico.DuracaoMinutos <= 0)
            return "Duração em minutos deve ser maior que zero.";
        if (servico.PrecoTabela <= 0)
            return "Preço de tabela deve ser maior que zero.";

        return null;
    }
}
