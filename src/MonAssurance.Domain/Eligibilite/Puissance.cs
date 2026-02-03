namespace MonAssurance.Domain.Eligibilite;

public sealed record Puissance
{
    private int Valeur { get; init; }

    public Puissance(int valeur)
    {
        Valeur = valeur;
    }

    public bool EstSuperieurA(int seuil)
    {
        return Valeur > seuil;
    }
}
