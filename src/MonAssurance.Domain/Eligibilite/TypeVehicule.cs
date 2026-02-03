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

        if (Valeur == "Moto")
        {
            return new Age(20);
        }

        if (Valeur == "Scooter")
        {
            return new Age(14);
        }

        return new Age(16);
    }
}
