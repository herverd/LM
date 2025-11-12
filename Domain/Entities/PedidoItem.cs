using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Entities
{
    public class PedidoItem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } 

        public Guid PedidoId { get; private set; } 
        public string Produto { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }

        public PedidoItem(Guid pedidoId, string produto, int quantidade, decimal precoUnitario)
        {
            PedidoId = pedidoId;
            Produto = produto;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
        }

        public decimal ObterSubtotal() => Quantidade * PrecoUnitario;
    }
}
