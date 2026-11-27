using BarbeariaApi.Data;
using BarbeariaApi.Models;

namespace BarbeariaApi.Endpoints;

/// <summary>
/// Rotas para consultar e atualizar os dados da barbearia.
/// </summary>
public static class BarbeariaEndpoints
{
    public static void MapBarbeariaEndpoints(this WebApplication app)
    {
        app.MapGet("/barbearia", () => Results.Ok(BarbeariaDados.Barbearia));

        app.MapPut("/barbearia", (Barbearia dados) =>
        {
            var erro = ValidarBarbearia(dados);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            var barbearia = BarbeariaDados.Barbearia;
            barbearia.Nome = dados.Nome;
            barbearia.Telefone = dados.Telefone;
            barbearia.Endereco = dados.Endereco;

            return Results.Ok(barbearia);
        });
    }

    private static string? ValidarBarbearia(Barbearia barbearia)
    {
        if (string.IsNullOrWhiteSpace(barbearia.Nome))
            return "Nome da barbearia é obrigatório.";
        if (string.IsNullOrWhiteSpace(barbearia.Telefone))
            return "Telefone da barbearia é obrigatório.";
        if (barbearia.Endereco is null || string.IsNullOrWhiteSpace(barbearia.Endereco.Rua))
            return "Rua do endereço é obrigatória.";
        if (string.IsNullOrWhiteSpace(barbearia.Endereco.Cidade))
            return "Cidade do endereço é obrigatória.";

        return null;
    }
}
