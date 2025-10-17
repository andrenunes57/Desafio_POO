using CorretoraImobiliaria.Dtos.Casa;
using CorretoraImobiliaria.Mappings;
using CorretoraImobiliaria.Models;
using Microsoft.AspNetCore.Mvc;

namespace CorretoraImobiliaria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasaController : ControllerBase
{
    public static readonly List<Casa> _casaBancoDeDados = [];

    [HttpGet]
    public ActionResult<IEnumerable<CasaResponseDto>> GetAll()
    {
        var response = _casaBancoDeDados.Select(c => c.ToResponseDto());
        return Ok(response);
    }

    [HttpGet("{id}")]
    public ActionResult<CasaResponseDto> GetById(Guid id)
    {
        var item = _casaBancoDeDados.FirstOrDefault(c => c.Id == id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item.ToResponseDto());
    }

    [HttpPost]
    public ActionResult<CasaResponseDto> Create([FromBody] CasaDto dto)
    {
        if (dto is null)
        {
            return BadRequest();
        }

        var casa = dto.ToCasa();
        _casaBancoDeDados.Add(casa);

        var response = casa.ToResponseDto();
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Guid id)
    {
        var removed = _casaBancoDeDados.RemoveAll(c => c.Id == id) > 0;
        if (removed == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}