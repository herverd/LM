using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPedidoItemRepository
    {
        Task AdicionarListaAsync(IEnumerable<PedidoItem> itens);
        Task<IEnumerable<PedidoItem>> ObterPorPedidoIdAsync(Guid pedidoId);
    }
}
