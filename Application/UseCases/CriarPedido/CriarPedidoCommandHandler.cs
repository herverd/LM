using Application.UseCases.CriarPedido;
using Domain.Entities;
using Domain.Repositories;
using Application.Services;
using Domain.Entities;
using Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.CriarPedido
{
    public class CriarPedidoCommandHandler : IRequestHandler<CriarPedidoCommand, Guid>
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPedidoItemRepository _itemRepository;
        private readonly IPublishingService _publishingService;

        public CriarPedidoCommandHandler(IPedidoRepository pedidoRepository,
                                         IPedidoItemRepository itemRepository,
                                         IPublishingService publishingService)
        {
            _pedidoRepository = pedidoRepository;
            _itemRepository = itemRepository;
            _publishingService = publishingService;
        }

        public async Task<Guid> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
        {
            // 1. Cria a entidade principal (SQL Server)
            var pedido = new Pedido(request.ClienteId);
            await _pedidoRepository.AdicionarAsync(pedido);

            // 2. Cria as entidades filhas (MongoDB)
            var itens = request.Itens.Select(dto =>
                new PedidoItem(pedido.Id, dto.Produto, dto.Quantidade, dto.PrecoUnitario)
            ).ToList();
            await _itemRepository.AdicionarListaAsync(itens);

            // 3. Persiste no SQL Server
            await _pedidoRepository.SaveChangesAsync();

            // 4. Publica o evento PedidoCriado (RabbitMQ/Kafka)
            var evento = new PedidoCriadoEvent(pedido.Id, pedido.ClienteId, pedido.Data, pedido.Status);
            await _publishingService.PublishAsync(evento, "pedido.criado");

            return pedido.Id;
        }
    }
}
