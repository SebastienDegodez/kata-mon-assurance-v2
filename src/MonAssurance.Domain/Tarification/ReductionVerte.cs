namespace MonAssurance.Domain.Tarification;

public sealed record ReductionVerte
{
    private Pourcentage Valeur { get; init; }

    private ReductionVerte(Pourcentage valeur)
    {
        Valeur = valeur;
    }

    public static ReductionVerte Electrique()
    {
        return new ReductionVerte(Pourcentage.Creer(0.20m));
    }

    public MontantEuros Appliquer(MontantEuros montant)
    {
        return Valeur.AppliquerReduction(montant);
    }
}
