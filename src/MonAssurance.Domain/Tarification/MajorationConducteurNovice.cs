namespace MonAssurance.Domain.Tarification;

public sealed record MajorationConducteurNovice
{
    private decimal Valeur { get; init; }

    private MajorationConducteurNovice(decimal valeur)
    {
        Valeur = valeur;
    }

    public static MajorationConducteurNovice Creer()
    {
        return new MajorationConducteurNovice(0.30m);
    }

    public decimal Pourcentage()
    {
        return Valeur;
    }
}
