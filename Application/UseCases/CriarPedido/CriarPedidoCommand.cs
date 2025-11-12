using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Domain.Entities;

namespace Application.UseCases.CriarPedido
{
    public class PedidoItemDto
    {
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }

    public class CriarPedidoCommand : IRequest<Guid>
    {
        public Guid ClienteId { get; set; }
        public List<PedidoItemDto> Itens { get; set; }
    }
}
