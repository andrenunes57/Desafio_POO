namespace CorretoraImobiliaria.Models;

public class Apartamento(string endereco, int numero, bool alugado, Proprietario proprietario, Inquilino inquilino, decimal valorBase)
    : Imovel(endereco, numero, alugado, proprietario, inquilino, valorBase)
{
    public override bool EstaAlugado()
    {
        return Alugado;
    }
}
