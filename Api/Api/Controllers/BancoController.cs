using Api_Bi.Dtos;
using Api_Bi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BancoController : ControllerBase
{
    private readonly IMovimientoService _movs;

    public BancoController(IMovimientoService movs)
    {
        _movs = movs;
    }

    [HttpGet("payments")]
    public async Task<IActionResult> PaymentGet([FromQuery] Guid customerId, CancellationToken ct)
    {
        var result = await _movs.PaymentGet(customerId, ct);
        if (!result.Success)
            return BadRequest(ApiResponse.Fail<object>(result.Message!));

        return Ok(ApiResponse.Ok(result.Data!, message: result.Data!.Count == 0 ? "Sin pagos." : null)); // ✅ infiere <List<PaymentResponse>>
    }

    [HttpPost("payments")]
    public async Task<IActionResult> PaymentRegister([FromBody] PaymentRegisterRequest dto, CancellationToken ct)
    {
        var result = await _movs.PaymentRegister(dto, ct);

        if (!result.Success)
            return BadRequest(ApiResponse.Fail<object>(result.Message!));

        return Ok(ApiResponse.Ok(result.Data!, "Pago registrado.")); 
    }
}
