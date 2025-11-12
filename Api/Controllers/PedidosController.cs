//using Application.UseCases.CriarPedido;
//using Application.UseCases.ObterPedido;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace LMOrders.Api.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class PedidosController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public PedidosController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        [HttpPost]
//        [ProducesResponseType(StatusCodes.Status201Created)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoCommand command)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            var pedidoId = await _mediator.Send(command);

//            return CreatedAtAction(nameof(ObterPedido), new { id = pedidoId }, new { Id = pedidoId });
//        }

//        [HttpGet("{id:guid}")]
//        [ProducesResponseType(typeof(PedidoDetalheDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> ObterPedido(Guid id)
//        {
//            try
//            {
//                var query = new ObterPedidoQuery { PedidoId = id };
//                var pedido = await _mediator.Send(query);
//                return Ok(pedido);
//            }
//            catch (KeyNotFoundException)
//            {
//                return NotFound();
//            }
//        }
//    }
//}

using LMOrders.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMOrders.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPublishingService _publishingService;

        public PedidosController(IPublishingService publishingService)
        {
            _publishingService = publishingService;
        }

        [HttpPost("publicar")]
        public async Task<IActionResult> PublicarPedido([FromBody] object pedido)
        {
            await _publishingService.PublishAsync(pedido, "pedido.criado");
            return Ok("Pedido publicado com sucesso!");
        }
    }
}

