namespace MonAssurance.Domain.Tarification;

public sealed record Pourcentage
{
    private decimal Valeur { get; init; }

    private Pourcentage(decimal valeur)
    {
        Valeur = valeur;
    }

    public static Pourcentage Creer(decimal valeur)
    {
        return new Pourcentage(valeur);
    }

    public MontantEuros AppliquerReduction(MontantEuros montant)
    {
        return montant.Reduire(Valeur);
    }

    public MontantEuros AppliquerMajoration(MontantEuros montant)
    {
        return montant.Majorer(Valeur);
    }
}
