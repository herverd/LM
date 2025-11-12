# LM Orders API

Microserviço de pedidos com integração híbrida (SQL + MongoDB) e mensageria via RabbitMQ.

##  Tecnologias
- .NET 8
- SQL Server (dados principais)
- MongoDB (itens do pedido)
- RabbitMQ (eventos assíncronos)
- Redis (cache)
- Docker Compose

## Como rodar localmente

```bash
# 1. Clonar o repositório
git clone https://github.com/seuusuario/LMOrders.git
cd LMOrders

# 2. Subir containers
docker-compose up --build
