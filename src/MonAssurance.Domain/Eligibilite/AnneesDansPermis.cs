namespace MonAssurance.Domain.Eligibilite;

public sealed record AnneesDansPermis
{
    private int Valeur { get; init; }

    public AnneesDansPermis(int valeur)
    {
        Valeur = valeur;
    }

    public bool EstAuMoins(int minimum)
    {
        return Valeur >= minimum;
    }
}
