using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Application.Commands.Rentals;
using MotoRental.Application.DTOs;
using MotoRental.Application.Queries.Rentals;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("locacao")]
[Produces("application/json")]
public class RentalsController(IMediator mediator, ILogger<RentalsController> logger) : ControllerBase
{
    /// <summary>
    ///     POST /locacao - Alugar uma moto.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRentalRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("POST /locacao - Creating rental for driver: {DriverId}, moto: {MotoId}",
            request.DeliveryDriverId, request.MotorcycleId);

        await mediator.Send(new CreateRentalCommand(request), cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>
    ///     GET /locacao/{id} - Consultar locação por id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RentalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /locacao/{Id} - Querying rental", id);

        var result = await mediator.Send(new GetRentalByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    ///     PUT /locacao/{id}/devolucao - Informar data de devolução e calcular valor.
    /// </summary>
    [HttpPut("{id}/devolucao")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReturnMotorcycle(string id, [FromBody] ReturnMotorcycleRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("PUT /locacao/{Id}/devolucao - Processing return", id);

        var result = await mediator.Send(new ReturnMotorcycleCommand(id, request), cancellationToken);

        return Ok(result);
    }
}