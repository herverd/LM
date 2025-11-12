using Domain.Entities;
using Domain.Repositories;
using LMOrders.Infrastructure.Data.Contexts;
using MongoDB.Driver;

namespace LMOrders.Infrastructure.Data.Repositories
{
    public class PedidoItemRepository : IPedidoItemRepository
    {
        private readonly IMongoCollection<PedidoItem> _items;

        public PedidoItemRepository(MongoDbContext context)
        {
            // Define a coleção a ser usada no MongoDB
            _items = context.PedidoItems;
        }

        public async Task AdicionarListaAsync(IEnumerable<PedidoItem> itens)
        {
            // Insere todos os documentos de itens de uma vez
            await _items.InsertManyAsync(itens);
        }

        public async Task<IEnumerable<PedidoItem>> ObterPorPedidoIdAsync(Guid pedidoId)
        {
            // Filtra pelo ID do Pedido (que é a chave estrangeira)
            var filter = Builders<PedidoItem>.Filter.Eq(i => i.PedidoId, pedidoId);
            return await _items.Find(filter).ToListAsync();
        }
    }
}