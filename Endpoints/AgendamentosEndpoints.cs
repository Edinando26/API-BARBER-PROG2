using BarbeariaApi.Data;
using BarbeariaApi.Models;

namespace BarbeariaApi.Endpoints;

/// <summary>
/// Rotas CRUD para os agendamentos (/agendamentos).
/// </summary>
public static class AgendamentosEndpoints
{
    public static void MapAgendamentosEndpoints(this WebApplication app)
    {
        // GET /agendamentos ou GET /agendamentos?status=Pendente
        app.MapGet("/agendamentos", (string? status) =>
        {
            if (string.IsNullOrWhiteSpace(status))
                return Results.Ok(BarbeariaDados.Agendamentos);

            if (!Enum.TryParse<StatusAgendamento>(status, ignoreCase: true, out var statusFiltro))
            {
                return Results.BadRequest(new
                {
                    mensagem = "Status inválido. Use: Pendente, Concluido ou Cancelado."
                });
            }

            var filtrados = BarbeariaDados.Agendamentos.Where(a => a.Status == statusFiltro);
            return Results.Ok(filtrados);
        });

        app.MapGet("/agendamentos/{id:int}", (int id) =>
        {
            var agendamento = BarbeariaDados.Agendamentos.FirstOrDefault(a => a.Id == id);
            if (agendamento is null)
                return Results.NotFound(new { mensagem = "Agendamento não encontrado." });

            return Results.Ok(agendamento);
        });

        app.MapPost("/agendamentos", (Agendamento novo) =>
        {
            var erro = ValidarAgendamento(novo);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            novo.Id = BarbeariaDados.ProximoId(BarbeariaDados.Agendamentos, a => a.Id);
            novo.Status = StatusAgendamento.Pendente;
            BarbeariaDados.Agendamentos.Add(novo);

            return Results.Created($"/agendamentos/{novo.Id}", novo);
        });

        app.MapPut("/agendamentos/{id:int}", (int id, Agendamento dados) =>
        {
            var agendamento = BarbeariaDados.Agendamentos.FirstOrDefault(a => a.Id == id);
            if (agendamento is null)
                return Results.NotFound(new { mensagem = "Agendamento não encontrado." });

            var erro = ValidarAgendamento(dados);
            if (erro is not null)
                return Results.BadRequest(new { mensagem = erro });

            agendamento.ClienteId = dados.ClienteId;
            agendamento.BarbeiroId = dados.BarbeiroId;
            agendamento.DataHora = dados.DataHora;
            agendamento.Status = dados.Status;
            agendamento.NotaAvaliacao = dados.NotaAvaliacao;
            agendamento.ComentarioAvaliacao = dados.ComentarioAvaliacao;
            agendamento.Itens = dados.Itens;

            return Results.Ok(agendamento);
        });

        // Rota extra simples para concluir o agendamento usando o método Concluir() do modelo
        app.MapPut("/agendamentos/{id:int}/conclusao", (int id, Agendamento? avaliacao) =>
        {
            var agendamento = BarbeariaDados.Agendamentos.FirstOrDefault(a => a.Id == id);
            if (agendamento is null)
                return Results.NotFound(new { mensagem = "Agendamento não encontrado." });

            if (avaliacao?.NotaAvaliacao is < 1 or > 5)
                return Results.BadRequest(new { mensagem = "A nota de avaliação deve estar entre 1 e 5." });

            agendamento.Concluir(avaliacao?.NotaAvaliacao, avaliacao?.ComentarioAvaliacao);
            return Results.Ok(agendamento);
        });

        app.MapDelete("/agendamentos/{id:int}", (int id) =>
        {
            var agendamento = BarbeariaDados.Agendamentos.FirstOrDefault(a => a.Id == id);
            if (agendamento is null)
                return Results.NotFound(new { mensagem = "Agendamento não encontrado." });

            BarbeariaDados.Agendamentos.Remove(agendamento);
            return Results.NoContent();
        });
    }

    private static string? ValidarAgendamento(Agendamento agendamento)
    {
        if (!BarbeariaDados.Clientes.Any(c => c.Id == agendamento.ClienteId))
            return $"Cliente com Id {agendamento.ClienteId} não encontrado.";

        if (!BarbeariaDados.Barbeiros.Any(b => b.Id == agendamento.BarbeiroId))
            return $"Barbeiro com Id {agendamento.BarbeiroId} não encontrado.";

        if (agendamento.DataHora == default)
            return "Data e hora do agendamento são obrigatórias.";

        if (agendamento.Itens is null || agendamento.Itens.Count == 0)
            return "O agendamento precisa ter pelo menos um serviço.";

        foreach (var item in agendamento.Itens)
        {
            if (!BarbeariaDados.Servicos.Any(s => s.Id == item.ServicoId))
                return $"Serviço com Id {item.ServicoId} não encontrado.";

            if (item.PrecoPraticado <= 0)
                return "O preço praticado de cada item deve ser maior que zero.";
        }

        if (agendamento.NotaAvaliacao is < 1 or > 5)
            return "A nota de avaliação deve estar entre 1 e 5.";

        return null;
    }
}
