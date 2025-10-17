using CorretoraImobiliaria.Dtos.Apartamento;
using CorretoraImobiliaria.Mappings;
using CorretoraImobiliaria.Models;
using Microsoft.AspNetCore.Mvc;

namespace CorretoraImobiliaria.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApartamentoController : ControllerBase
{
    public static readonly List<Apartamento> _apartamentoBancoDeDados = [];

    [HttpGet]
    public ActionResult<IEnumerable<ApartamentoResponseDto>> GetAll()
    {
        var response = _apartamentoBancoDeDados.Select(a => a.ToResponseDto());
        return Ok(response);
    }

    [HttpGet("{id}")]
    public ActionResult<ApartamentoResponseDto> GetById(Guid id)
    {
        var item = _apartamentoBancoDeDados.FirstOrDefault(a => a.Id == id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item.ToResponseDto());
    }

    [HttpPost]
    public ActionResult<ApartamentoResponseDto> Create([FromBody] ApartamentoDto dto)
    {
        if (dto is null)
        {
            return BadRequest();
        }

        var apartamento = dto.ToApartamento();
        _apartamentoBancoDeDados.Add(apartamento);

        var response = apartamento.ToResponseDto();
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Guid id)
    {
        var removed = _apartamentoBancoDeDados.RemoveAll(a => a.Id == id) > 0;
        if (removed == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}