namespace BarbeariaApi.Models;

/// <summary>
/// Serviço oferecido no catálogo da barbearia (corte, barba, etc.).
/// </summary>
public class Servico
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int DuracaoMinutos { get; set; }
    public decimal PrecoTabela { get; set; }
}
