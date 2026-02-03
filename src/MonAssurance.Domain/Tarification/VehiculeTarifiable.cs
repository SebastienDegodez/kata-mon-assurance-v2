namespace MonAssurance.Domain.Tarification;

public sealed record VehiculeTarifiable
{
    private Motorisation Motorisation { get; init; }

    public VehiculeTarifiable(Motorisation motorisation)
    {
        Motorisation = motorisation;
    }

    public MontantEuros AppliquerReductionEcologique(MontantEuros montant)
    {
        if (Motorisation.EstElectrique())
        {
            var reduction = ReductionVerte.Electrique();
            return reduction.Appliquer(montant);
        }

        return montant;
    }
}
