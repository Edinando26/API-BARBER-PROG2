namespace BarbeariaApi.Models;

/// <summary>
/// Cliente que agenda horários na barbearia.
/// </summary>
public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
}
