namespace BarbeariaApi.Models;

/// <summary>
/// Agendamento de um cliente com um barbeiro, contendo os serviços escolhidos.
/// </summary>
public class Agendamento
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int BarbeiroId { get; set; }
    public DateTime DataHora { get; set; }
    public StatusAgendamento Status { get; set; } = StatusAgendamento.Pendente;
    public int? NotaAvaliacao { get; set; }
    public string? ComentarioAvaliacao { get; set; }
    public List<ItemAgendamento> Itens { get; set; } = new();

    /// <summary>
    /// Marca o agendamento como concluído e registra avaliação opcional.
    /// </summary>
    public void Concluir(int? nota = null, string? comentario = null)
    {
        Status = StatusAgendamento.Concluido;
        NotaAvaliacao = nota;
        ComentarioAvaliacao = comentario;
    }
}
