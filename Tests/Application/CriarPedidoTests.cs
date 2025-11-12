using Application.Services;
using Application.UseCases.CriarPedido;
using Domain.Entities;
using Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace LMOrders.Tests.Application
{
    public class CriarPedidoTests
    {
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IPedidoItemRepository> _itemRepoMock;
        private readonly Mock<IPublishingService> _pubServiceMock;
        private readonly CriarPedidoCommandHandler _handler;

        public CriarPedidoTests()
        {
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _itemRepoMock = new Mock<IPedidoItemRepository>();
            _pubServiceMock = new Mock<IPublishingService>();

            // Setup para Pedido ser capturado no handler e retornar no AdicionarAsync
            _pedidoRepoMock.Setup(r => r.AdicionarAsync(It.IsAny<Pedido>()))
                           .Callback<Pedido>((p) => p = new Pedido(Guid.NewGuid())); // Simula a criação

            _handler = new CriarPedidoCommandHandler(_pedidoRepoMock.Object, _itemRepoMock.Object, _pubServiceMock.Object);
        }

        // Requisito 6: Teste Unitário 1 (Teste de Fluxo Principal)
        [Fact]
        public async Task Handle_DeveCriarPedidoEPublicarEvento()
        {
            var clienteId = Guid.NewGuid();
            var command = new CriarPedidoCommand
            {
                ClienteId = clienteId,
                Itens = new List<PedidoItemDto>
                {
                    new PedidoItemDto { Produto = "Mouse", Quantidade = 1, PrecoUnitario = 50.00m }
                }
            };

            var resultId = await _handler.Handle(command, CancellationToken.None);

            // Assert
            // 1. Deve adicionar o Pedido (SQL)
            _pedidoRepoMock.Verify(r => r.AdicionarAsync(It.Is<Pedido>(p => p.ClienteId == clienteId)), Times.Once);
            // 2. Deve adicionar os Itens (Mongo)
            _itemRepoMock.Verify(r => r.AdicionarListaAsync(It.Is<IEnumerable<PedidoItem>>(
                items => items.Count() == 1 && items.First().Produto == "Mouse")), Times.Once);
            // 3. Deve salvar as mudanças do SQL
            _pedidoRepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            // 4. Deve publicar o evento
            _pubServiceMock.Verify(s => s.PublishAsync(
                It.IsAny<PedidoCriadoEvent>(), "pedido.criado"), Times.Once);

            Assert.NotEqual(Guid.Empty, resultId);
        }

        // Requisito 6: Teste Unitário 2 (Teste de Falha de Persistência)
        [Fact]
        public async Task Handle_EmCasoDeFalhaNoSQLServer_NaoDevePublicarEvento()
        {
            // Arrange
            var command = new CriarPedidoCommand { ClienteId = Guid.NewGuid(), Itens = new List<PedidoItemDto>() };

            // Simula uma exceção na persistência (SQL SaveChanges)
            _pedidoRepoMock.Setup(r => r.SaveChangesAsync()).ThrowsAsync(new DbUpdateException());

            // Act & Assert
            // Espera que a exceção seja lançada
            await Assert.ThrowsAsync<DbUpdateException>(() => _handler.Handle(command, CancellationToken.None));

            // Não deve publicar o evento
            _pubServiceMock.Verify(s => s.PublishAsync(
                It.IsAny<PedidoCriadoEvent>(), It.IsAny<string>()), Times.Never);
        }
    }
}