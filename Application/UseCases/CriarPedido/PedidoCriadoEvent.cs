using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.CriarPedido
{
    // Evento a ser publicado na fila
    public class PedidoCriadoEvent
    {
        public Guid PedidoId { get; set; }
        public Guid ClienteId { get; set; }
        public DateTime DataCriacao { get; set; }
        public string StatusInicial { get; set; }

        public PedidoCriadoEvent(Guid pedidoId, Guid clienteId, DateTime dataCriacao, string statusInicial)
        {
            PedidoId = pedidoId;
            ClienteId = clienteId;
            DataCriacao = dataCriacao;
            StatusInicial = statusInicial;
        }
    }
}
