namespace MonAssurance.Domain.Tarification;

public sealed record Motorisation
{
    private string Valeur { get; init; }

    public Motorisation(string valeur)
    {
        Valeur = valeur;
    }

    public bool EstVerte()
    {
        return Valeur == "Électrique" || Valeur == "Hybride";
    }
}
