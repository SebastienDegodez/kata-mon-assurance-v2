namespace MonAssurance.Application.Eligibilite;

public sealed record MotifRefus
{
    private string Valeur { get; init; }

    private MotifRefus(string valeur)
    {
        Valeur = valeur;
    }

    public static MotifRefus AgeTropJeune()
    {
        return new MotifRefus("Le conducteur est trop jeune pour ce type de véhicule");
    }

    public static MotifRefus ManqueExperience()
    {
        return new MotifRefus("Le conducteur manque d'expérience pour cette puissance");
    }
}
