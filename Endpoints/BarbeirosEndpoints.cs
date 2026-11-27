using BarbeariaApi.Data;
using BarbeariaApi.Models;

namespace BarbeariaApi.Endpoints;

/// <summary>
/// Rotas CRUD para os barbeiros (/barbeiros).
/// </summary>
public static class BarbeirosEndpoints
{
    public static void MapBarbeirosEndpoints(this WebApplication app)
    {
        // GET /barbeiros ou GET /barbeiros?especialidade=barba
        app.MapGet("/barbeiros", (string? especialidade) =>
        {
            if (string.IsNullOrWhiteSpace(especialidade))
                return Results.Ok(BarbeariaDados.Barbeiros);

            var filtrados = BarbeariaDados.Barbeiros.Where(b =>
                b.Especialidades.Any(e => e.Contains(especialidade, StringComparison.OrdinalIgnoreCase)));

            return Results.Ok(filtrados);
        });

        app.MapGet("/barbeiros/{id:int}", (int id) =>
        {
            var barbeiro = BarbeariaDados.Barbeiros.FirstOrDefault(b => b.Id == id);
            if (barbeiro is null)
                return Results.NotFound(new { mensagem = "Barbeiro não encontrado." });

            return Results.Ok(barbeiro);
        });

        app.MapPost("/barbeiros", (Barbeiro novo) =>
        {
            var erro = ValidarBarbeiro(novo);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            novo.Id = BarbeariaDados.ProximoId(BarbeariaDados.Barbeiros, b => b.Id);
            BarbeariaDados.Barbeiros.Add(novo);

            return Results.Created($"/barbeiros/{novo.Id}", novo);
        });

        app.MapPut("/barbeiros/{id:int}", (int id, Barbeiro dados) =>
        {
            var barbeiro = BarbeariaDados.Barbeiros.FirstOrDefault(b => b.Id == id);
            if (barbeiro is null)
                return Results.NotFound(new { mensagem = "Barbeiro não encontrado." });

            var erro = ValidarBarbeiro(dados);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            barbeiro.Nome = dados.Nome;
            barbeiro.Telefone = dados.Telefone;
            barbeiro.Especialidades = dados.Especialidades ?? new List<string>();

            return Results.Ok(barbeiro);
        });

        app.MapDelete("/barbeiros/{id:int}", (int id) =>
        {
            var barbeiro = BarbeariaDados.Barbeiros.FirstOrDefault(b => b.Id == id);
            if (barbeiro is null)
                return Results.NotFound(new { mensagem = "Barbeiro não encontrado." });

            BarbeariaDados.Barbeiros.Remove(barbeiro);
            return Results.NoContent();
        });
    }

    private static string? ValidarBarbeiro(Barbeiro barbeiro)
    {
        if (string.IsNullOrWhiteSpace(barbeiro.Nome))
            return "Nome do barbeiro é obrigatório.";
        if (string.IsNullOrWhiteSpace(barbeiro.Telefone))
            return "Telefone do barbeiro é obrigatório.";

        return null;
    }
}
