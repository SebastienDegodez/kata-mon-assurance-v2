namespace MonAssurance.Domain.Tarification;

public sealed record ReductionVerte
{
    private decimal Valeur { get; init; }

    private ReductionVerte(decimal valeur)
    {
        Valeur = valeur;
    }

    public static ReductionVerte Electrique()
    {
        return new ReductionVerte(0.20m);
    }

    public static ReductionVerte Hybride()
    {
        return new ReductionVerte(0.10m);
    }

    public decimal Pourcentage()
    {
        return Valeur;
    }
}
