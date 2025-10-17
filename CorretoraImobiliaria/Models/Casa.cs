namespace CorretoraImobiliaria.Models;

public class Casa(string endereco, int numero, bool alugado, Proprietario proprietario, Inquilino inquilino, decimal valorBase)
    : Imovel(endereco, numero, alugado, proprietario, inquilino, valorBase)
{
    public override bool EstaAlugado()
    {
        return Alugado;
    }

    public override decimal CalcularAluguel(int meses)
    {
        decimal valorTotal = base.CalcularAluguel(meses);

        // Aplicar desconto para contratos longos
        if (meses >= 12)
        {
            valorTotal *= 0.9m; // 10% de desconto
        }
        else if (meses >= 6)
        {
            valorTotal *= 0.95m; // 5% de desconto
        }

        return valorTotal;
    }
}
