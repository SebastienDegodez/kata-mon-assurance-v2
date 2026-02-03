namespace MonAssurance.Domain.Eligibilite;

public sealed record TypeVehicule
{
    private string Valeur { get; init; }

    public TypeVehicule(string valeur)
    {
        Valeur = valeur;
    }

    public Age AgeMinimumRequis()
    {
        if (Valeur == "Voiture")
        {
            return new Age(18);
        }

        return new Age(16);
    }
}
