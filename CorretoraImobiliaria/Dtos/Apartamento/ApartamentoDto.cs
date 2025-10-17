using System.ComponentModel.DataAnnotations;
using CorretoraImobiliaria.Models;

namespace CorretoraImobiliaria.Dtos.Apartamento;

public class ApartamentoDto
{
    [Required]
    public string Endereco { get; set; } = null!;

    [Required]
    public int Numero { get; set; }

    [Required]
    public bool Alugado { get; set; }

    [Required]
    public Proprietario Proprietario { get; set; } = null!;
    
    [Required]
    public Inquilino Inquilino { get; set; } = null!;
    
    [Required]
    public decimal ValorBase { get; set; }
}