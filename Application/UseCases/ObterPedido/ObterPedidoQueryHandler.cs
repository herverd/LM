using Application.UseCases.ObterPedido;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LMOrders.Application.UseCases.ObterPedido
{
    public class ObterPedidoQueryHandler : IRequestHandler<ObterPedidoQuery, PedidoDetalheDto>
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPedidoItemRepository _itemRepository;
        private readonly IDistributedCache _cache;
        private const string CacheKeyPrefix = "pedido:";
        private static readonly DistributedCacheEntryOptions CacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2) // 2 minutos de cache conforme solicitado
        };

        public ObterPedidoQueryHandler(IPedidoRepository pedidoRepository,
                                       IPedidoItemRepository itemRepository,
                                       IDistributedCache cache)
        {
            _pedidoRepository = pedidoRepository;
            _itemRepository = itemRepository;
            _cache = cache;
        }

        public async Task<PedidoDetalheDto> Handle(ObterPedidoQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = $"{CacheKeyPrefix}{request.PedidoId}";

            // 1. Tenta obter do Redis
            var cachedData = await _cache.GetStringAsync(cacheKey, cancellationToken);
            if (!string.IsNullOrEmpty(cachedData))
            {
                return JsonSerializer.Deserialize<PedidoDetalheDto>(cachedData);
            }

            // 2. Obtém do SQL Server
            var pedido = await _pedidoRepository.ObterPorIdAsync(request.PedidoId)
                ?? throw new KeyNotFoundException($"Pedido {request.PedidoId} não encontrado.");

            // 3. Obtém do MongoDB
            var itens = await _itemRepository.ObterPorPedidoIdAsync(request.PedidoId);

            // 4. Integração e Mapeamento
            var detalhesItens = itens.Select(i => new PedidoItemDetalheDto
            {
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList();

            var valorTotal = itens.Sum(i => i.ObterSubtotal());

            var dto = new PedidoDetalheDto
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                Data = pedido.Data,
                Status = pedido.Status,
                Itens = detalhesItens,
                ValorTotal = valorTotal
            };

            // 5. Salva no Redis e retorna
            var jsonString = JsonSerializer.Serialize(dto);
            await _cache.SetStringAsync(cacheKey, jsonString, CacheOptions, cancellationToken);

            return dto;
        }
    }
}
