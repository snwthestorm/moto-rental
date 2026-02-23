using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Application.Commands.DeliveryDrivers;
using MotoRental.Application.DTOs;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("entregadores")]
[Produces("application/json")]
public class DeliveryDriversController(IMediator mediator, ILogger<DeliveryDriversController> logger)
    : ControllerBase
{
    /// <summary>
    ///     POST /entregadores - Cadastrar entregador.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDeliveryDriverRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("POST /entregadores - Creating delivery driver: {Id}", request.Identifier);

        await mediator.Send(new CreateDeliveryDriverCommand(request), cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>
    ///     POST /entregadores/{id}/cnh - Enviar foto da CNH.
    /// </summary>
    [HttpPost("{id}/cnh")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadCnhImage(string id, [FromBody] UpdateCnhImageRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("POST /entregadores/{Id}/cnh - Uploading CNH image", id);

        await mediator.Send(new UploadCnhImageCommand(id, request), cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }
}