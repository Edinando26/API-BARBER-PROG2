using BarbeariaApi.Models;

namespace BarbeariaApi.Data;

/// <summary>
/// Armazenamento em memória da barbearia (os dados são reiniciados quando a API para).
/// </summary>
public static class BarbeariaDados
{
    public static Barbearia Barbearia { get; } = new()
    {
        Id = 1,
        Nome = "Barbearia Navalha de Ouro",
        Telefone = "(49) 99999-0000",
        Endereco = new Endereco
        {
            Rua = "Av. Brasil",
            Numero = "123",
            Cidade = "Pinhalzinho"
        }
    };

    public static List<Barbeiro> Barbeiros { get; } = new()
    {
        new Barbeiro
        {
            Id = 1,
            Nome = "Carlos Silva",
            Telefone = "(49) 99911-1111",
            Especialidades = new List<string> { "Degradê", "Barba" }
        },
        new Barbeiro
        {
            Id = 2,
            Nome = "Marcos Souza",
            Telefone = "(49) 99922-2222",
            Especialidades = new List<string> { "Corte Social", "Sobrancelha" }
        }
    };

    public static List<Cliente> Clientes { get; } = new()
    {
        new Cliente
        {
            Id = 1,
            Nome = "João Pedro",
            Telefone = "(49) 98811-1111"
        },
        new Cliente
        {
            Id = 2,
            Nome = "Lucas Oliveira",
            Telefone = "(49) 98822-2222"
        }
    };

    public static List<Servico> Servicos { get; } = new()
    {
        new Servico
        {
            Id = 1,
            Nome = "Corte Masculino",
            DuracaoMinutos = 30,
            PrecoTabela = 40.00m
        },
        new Servico
        {
            Id = 2,
            Nome = "Barba",
            DuracaoMinutos = 20,
            PrecoTabela = 30.00m
        },
        new Servico
        {
            Id = 3,
            Nome = "Corte + Barba",
            DuracaoMinutos = 50,
            PrecoTabela = 65.00m
        }
    };

    public static List<Agendamento> Agendamentos { get; } = new()
    {
        new Agendamento
        {
            Id = 1,
            ClienteId = 1,
            BarbeiroId = 1,
            DataHora = new DateTime(2026, 11, 28, 14, 0, 0),
            Status = StatusAgendamento.Pendente,
            Itens = new List<ItemAgendamento>
            {
                new ItemAgendamento { ServicoId = 1, PrecoPraticado = 40.00m },
                new ItemAgendamento { ServicoId = 2, PrecoPraticado = 30.00m }
            }
        },
        new Agendamento
        {
            Id = 2,
            ClienteId = 2,
            BarbeiroId = 2,
            DataHora = new DateTime(2026, 11, 26, 10, 30, 0),
            Status = StatusAgendamento.Concluido,
            NotaAvaliacao = 5,
            ComentarioAvaliacao = "Atendimento excelente!",
            Itens = new List<ItemAgendamento>
            {
                new ItemAgendamento { ServicoId = 3, PrecoPraticado = 65.00m }
            }
        }
    };

    /// <summary>
    /// Gera o próximo ID sequencial para uma lista em memória.
    /// </summary>
    public static int ProximoId<T>(List<T> lista, Func<T, int> obterId)
    {
        return lista.Count > 0 ? lista.Max(obterId) + 1 : 1;
    }
}
