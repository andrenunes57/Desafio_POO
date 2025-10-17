using CorretoraImobiliaria.Dtos.Aluguel;
using Microsoft.AspNetCore.Mvc;

namespace CorretoraImobiliaria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AluguelController : ControllerBase
{
    [HttpPost("{id}/calcular-aluguel")]
    public ActionResult<decimal> CalcularAluguel(Guid id, [FromBody] CalculoAluguelRequestDto request)
    {
        var casa = CasaController._casaBancoDeDados.FirstOrDefault(c => c.Id == id);
        if (casa is null)
        {
            return NotFound();
        }

        try
        {
            var valorTotal = casa.CalcularAluguel(request.Meses);
            return Ok(valorTotal);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}