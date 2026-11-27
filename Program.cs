using System.Text.Json.Serialization;
using BarbeariaApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Faz os enums (como StatusAgendamento) aparecerem como texto no JSON (ex: "Pendente") em vez de números
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    mensagem = "API REST da Barbearia funcionando!",
    rotas = new[] { "/barbearia", "/servicos", "/barbeiros", "/clientes", "/agendamentos" }
}));

// Registra as rotas de cada recurso (separadas na pasta Endpoints/)
app.MapBarbeariaEndpoints();
app.MapServicosEndpoints();
app.MapBarbeirosEndpoints();
app.MapClientesEndpoints();
app.MapAgendamentosEndpoints();

// Porta fixa: a turma toda usa o mesmo endereço
app.Run("http://localhost:5000");
