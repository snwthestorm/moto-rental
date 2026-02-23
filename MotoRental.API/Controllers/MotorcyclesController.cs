using MediatR;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Application.Commands.Motorcycles;
using MotoRental.Application.DTOs;
using MotoRental.Application.Queries.Motorcycles;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("motos")]
[Produces("application/json")]
public class MotorcyclesController(IMediator mediator, ILogger<MotorcyclesController> logger) : ControllerBase
{
    /// <summary>
    ///     POST /motos - Cadastrar uma nova moto.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMotorcycleRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("POST /motos - Creating motorcycle: {Id}", request.Identifier);

        await mediator.Send(new CreateMotorcycleCommand(request), cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    /// <summary>
    ///     GET /motos - Consultar motos existentes (filtro opcional por placa).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MotorcycleResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? placa, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /motos - Querying motorcycles, plate filter: {Plate}", placa ?? "none");

        var result = await mediator.Send(new GetMotorcyclesQuery(placa), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    ///     GET /motos/{id} - Consultar moto por id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MotorcycleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /motos/{Id} - Querying motorcycle", id);

        var result = await mediator.Send(new GetMotorcycleByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    ///     PUT /motos/{id}/placa - Modificar a placa de uma moto.
    /// </summary>
    [HttpPut("{id}/placa")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateLicensePlate(string id, [FromBody] UpdateLicensePlateRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("PUT /motos/{Id}/placa - Updating license plate", id);

        var result = await mediator.Send(new UpdateLicensePlateCommand(id, request), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    ///     DELETE /motos/{id} - Remover uma moto.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        logger.LogInformation("DELETE /motos/{Id} - Deleting motorcycle", id);

        await mediator.Send(new DeleteMotorcycleCommand(id), cancellationToken);

        return Ok();
    }
}