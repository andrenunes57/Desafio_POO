using CorretoraImobiliaria.Dtos.Apartamento;
using CorretoraImobiliaria.Models;

namespace CorretoraImobiliaria.Mappings;

public static class ApartamentoMapperExtensions
{
    public static Apartamento ToApartamento(this ApartamentoDto dto)
    {
        return new Apartamento(dto.Endereco, dto.Numero, dto.Alugado, dto.Proprietario, dto.Inquilino, dto.ValorBase);
    }

    public static ApartamentoResponseDto ToResponseDto(this Apartamento apartamento)
    {
        return new ApartamentoResponseDto
        {
            Id = apartamento.Id,
            Endereco = apartamento.Endereco,
            Numero = apartamento.Numero,
            Alugado = apartamento.Alugado,
            Proprietario = apartamento.Proprietario,
            Inquilino = apartamento.Inquilino,
            ValorBase = apartamento.ValorBase
        };
    }
}