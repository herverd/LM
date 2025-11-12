using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Pedido
    {
        public Guid Id { get; private set; }
        public Guid ClienteId { get; private set; }
        public DateTime Data { get; private set; }
        public string Status { get; private set; } 

        // Construtor privado para ORM e público para uso no domínio/aplicação
        private Pedido() { }

        public Pedido(Guid clienteId)
        {
            Id = Guid.NewGuid();
            ClienteId = clienteId;
            Data = DateTime.UtcNow;
            Status = "Recebido";
        }

        public void AtualizarStatus(string novoStatus)
        {
            Status = novoStatus;
        }
    }
}
