using Domain.Entities;
using Domain.Repositories;
using LMOrders.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LMOrders.Infrastructure.Data.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly SqlDbContext _context;

        public PedidoRepository(SqlDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
        }

        public Task<Pedido> ObterPorIdAsync(Guid id)
        {
            return _context.Pedidos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}