using Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace LMOrders.Infrastructure.Data.Contexts
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;
        private const string DatabaseName = "LMOrders";

        public MongoDbContext(IConfiguration configuration)
        {
            // Obtém a string de conexão (ex: "mongodb://mongodb:27017")
            var connectionString = configuration.GetConnectionString("MongoDb");
            var client = new MongoClient(connectionString);

            _database = client.GetDatabase(DatabaseName);
        }

        public IMongoCollection<PedidoItem> PedidoItems =>
            _database.GetCollection<PedidoItem>("PedidoItems");
    }
}