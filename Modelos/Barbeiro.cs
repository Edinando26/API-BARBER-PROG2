namespace BarbeariaApi.Models;

/// <summary>
/// Profissional que realiza os atendimentos na barbearia.
/// </summary>
public class Barbeiro
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public List<string> Especialidades { get; set; } = new();
}
