namespace MonAssurance.Domain.Tarification;

public sealed record MajorationConducteurNovice
{
    private Pourcentage Valeur { get; init; }

    private MajorationConducteurNovice(Pourcentage valeur)
    {
        Valeur = valeur;
    }

    public static MajorationConducteurNovice Creer()
    {
        return new MajorationConducteurNovice(Pourcentage.Creer(0.50m));
    }

    public MontantEuros Appliquer(MontantEuros montant)
    {
        return Valeur.AppliquerMajoration(montant);
    }
}
