namespace BarbeariaApi.Models;

/// <summary>
/// Endereço físico da barbearia (composição).
/// </summary>
public class Endereco
{
    public string Rua { get; set; } = "";
    public string Numero { get; set; } = "";
    public string Cidade { get; set; } = "";
}
