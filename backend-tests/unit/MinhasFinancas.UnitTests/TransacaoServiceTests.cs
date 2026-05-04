using Xunit;
using Moq;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Application.DTOs;

public class TransacaoServiceTests
{
    [Fact]
    public async Task Nao_Deve_Permitir_Receita_Para_Menor_De_Idade()
    {
        var mockUnitOfWork = new Mock<IUnitOfWork>();

        var pessoa = new Pessoa
        {
            Nome = "Ruan",
            DataNascimento = DateTime.Today.AddYears(-15)
        };

        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        mockUnitOfWork.Setup(x => x.Pessoas.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(pessoa);

        mockUnitOfWork.Setup(x => x.Categorias.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(categoria);

        var service = new TransacaoService(mockUnitOfWork.Object);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário",
            Valor = 1000,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(dto));
    }

    [Fact]
    public async Task Nao_Deve_Permitir_Receita_Com_Categoria_De_Despesa()
    {
        var mockUnitOfWork = new Mock<IUnitOfWork>();

        var pessoa = new Pessoa
        {
            Nome = "Scooby",
            DataNascimento = DateTime.Today.AddYears(-25)
        };

        var categoria = new Categoria
        {
            Descricao = "Mercado",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        mockUnitOfWork.Setup(x => x.Pessoas.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(pessoa);

        mockUnitOfWork.Setup(x => x.Categorias.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(categoria);

        var service = new TransacaoService(mockUnitOfWork.Object);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário",
            Valor = 1000,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(dto));
    }

    [Fact]
    public async Task Deve_Permitir_Receita_Para_Maior_De_Idade_Com_Categoria_De_Receita()
    {
        var mockUnitOfWork = new Mock<IUnitOfWork>();

        var pessoa = new Pessoa
        {
            Nome = "Mu",
            DataNascimento = DateTime.Today.AddYears(-30)
        };

        var categoria = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        mockUnitOfWork.Setup(x => x.Pessoas.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(pessoa);

        mockUnitOfWork.Setup(x => x.Categorias.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(categoria);

        mockUnitOfWork.Setup(x => x.Transacoes.AddAsync(It.IsAny<Transacao>()))
            .Returns(Task.CompletedTask);

        mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var service = new TransacaoService(mockUnitOfWork.Object);

        var dto = new CreateTransacaoDto
        {
            Descricao = "Salário mensal",
            Valor = 3000,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Today
        };

        var resultado = await service.CreateAsync(dto);

        Assert.NotNull(resultado);
        Assert.Equal("Salário mensal", resultado.Descricao);
        Assert.Equal(3000, resultado.Valor);
        Assert.Equal(Transacao.ETipo.Receita, resultado.Tipo);

        mockUnitOfWork.Verify(x => x.Transacoes.AddAsync(It.IsAny<Transacao>()), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}