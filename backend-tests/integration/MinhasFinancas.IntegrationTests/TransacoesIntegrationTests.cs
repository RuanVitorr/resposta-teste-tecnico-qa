using System.Net;
using System.Net.Http.Json;
using Xunit;

public class TransacoesIntegrationTests
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://localhost:5135")
    };

    [Fact]
    public async Task BUG_01_Menor_De_Idade_Com_Receita_Deve_Retornar_500()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/Transacoes", new
        {
            descricao = "Freelance",
            valor = 1000,
            tipo = 1,
            categoriaId = "5c571501-42b8-4041-9339-38be43c3370c",
            pessoaId = "84405347-9459-4d02-8109-5b458778244b",
            data = "2024-01-01"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("Ocorreu um erro interno no servidor.", body);
    }

    [Fact]
    public async Task BUG_02_Transacao_Valida_Deve_Retornar_500_Ao_Tentar_Salvar()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/Transacoes", new
        {
            descricao = "reelance",
            valor = 2000,
            tipo = 1,
            categoriaId = "5c571501-42b8-4041-9339-38be43c3370c",
            pessoaId = "adda3679-1e22-4c3f-8c34-a7cf9d69619b",
            data = "2024-01-01"
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("Ocorreu um erro interno no servidor.", body);
    }

    [Fact]
    public async Task BUG_03_GET_Transacoes_Deve_Retornar_500_Por_Erro_De_Banco()
    {
        var response = await _client.GetAsync("/api/v1/Transacoes");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("no such column: t.Data", body);
    }
}