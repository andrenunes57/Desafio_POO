namespace CorretoraImobiliaria.Models;

public abstract class Imovel
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Endereco { get; protected set; }
    public int Numero { get; protected set; }
    public bool Alugado { get; protected set; }
    public Proprietario Proprietario { get; protected set; }
    public Inquilino Inquilino { get; protected set; }
    public decimal ValorBase { get; protected set; }

    public Imovel(string endereco, int numero, bool alugado, Proprietario proprietario, Inquilino inquilino, decimal valorBase)
    {
        Endereco = endereco;
        Numero = numero;
        Alugado = alugado;
        Proprietario = proprietario;
        Inquilino = inquilino;
        ValorBase = valorBase;
    }

    public abstract bool EstaAlugado();

    public string ContatoProprietário()
    {
        throw new NotImplementedException();
    }

    public virtual decimal CalcularAluguel(int meses)
    {
        if (meses <= 0)
            throw new ArgumentException("O período deve ser maior que zero.", nameof(meses));

        if (!Alugado)
            throw new InvalidOperationException("Imóvel não está alugado.");

        return ValorBase * meses;
    }
}
