namespace MonAssurance.Domain.Tarification;

public sealed record MontantEuros
{
    private decimal Valeur { get; init; }

    public MontantEuros(decimal valeur)
    {
        Valeur = valeur;
    }

    public MontantEuros Appliquer(ReductionVerte reduction)
    {
        return new MontantEuros(Valeur * (1 - reduction.Pourcentage()));
    }

    public MontantEuros Appliquer(MajorationConducteurNovice majoration)
    {
        return new MontantEuros(Valeur * (1 + majoration.Pourcentage()));
    }
}
