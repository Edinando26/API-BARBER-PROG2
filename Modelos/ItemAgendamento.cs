namespace BarbeariaApi.Models;

/// <summary>
/// Item de um agendamento, ligando um serviço ao preço cobrado naquele atendimento.
/// </summary>
public class ItemAgendamento
{
    public int ServicoId { get; set; }
    public decimal PrecoPraticado { get; set; }
}
