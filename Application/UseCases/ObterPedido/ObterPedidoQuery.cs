using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;

namespace Application.UseCases.ObterPedido
{
    public class PedidoDetalheDto
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime Data { get; set; }
        public string Status { get; set; }
        public List<PedidoItemDetalheDto> Itens { get; set; }
        public decimal ValorTotal { get; set; }
    }

    public class PedidoItemDetalheDto
    {
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }

    public class ObterPedidoQuery : IRequest<PedidoDetalheDto>
    {
        public Guid PedidoId { get; set; }
    }
}
