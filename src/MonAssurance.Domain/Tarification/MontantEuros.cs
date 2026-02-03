namespace MonAssurance.Domain.Tarification;

public sealed record MontantEuros
{
    private decimal Valeur { get; init; }

    public MontantEuros(decimal valeur)
    {
        Valeur = valeur;
    }

    public MontantEuros Reduire(decimal pourcentage)
    {
        return new MontantEuros(Valeur * (1 - pourcentage));
    }

    public MontantEuros Majorer(decimal pourcentage)
    {
        return new MontantEuros(Valeur * (1 + pourcentage));
    }

    public decimal ObtenirValeur()
    {
        return Valeur;
    }
}
