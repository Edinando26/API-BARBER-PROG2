namespace BarbeariaApi.Models;

/// <summary>
/// Dados principais da barbearia.
/// </summary>
public class Barbearia
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public Endereco Endereco { get; set; } = new();
}
