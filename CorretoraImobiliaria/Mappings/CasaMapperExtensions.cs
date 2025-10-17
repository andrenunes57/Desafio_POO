using CorretoraImobiliaria.Dtos.Casa;
using CorretoraImobiliaria.Models;

namespace CorretoraImobiliaria.Mappings;

public static class CasaMapperExtensions
{
    public static Casa ToCasa(this CasaDto dto)
    {
        return new Casa(dto.Endereco, dto.Numero, dto.Alugado, dto.Proprietario, dto.Inquilino, dto.ValorBase);
    }

    public static CasaResponseDto ToResponseDto(this Casa casa)
    {
        return new CasaResponseDto
        {
            Id = casa.Id,
            Endereco = casa.Endereco,
            Numero = casa.Numero,
            Alugado = casa.Alugado,
            Proprietario = casa.Proprietario,
            Inquilino = casa.Inquilino,
            ValorBase = casa.ValorBase
        };
    }
}