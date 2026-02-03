namespace MonAssurance.Domain.Eligibilite;

public sealed record Age
{
    private int Valeur { get; init; }

    public Age(int valeur)
    {
        Valeur = valeur;
    }

    public bool EstAuMoins(Age ageMinimum)
    {
        return Valeur >= ageMinimum.Valeur;
    }
}
