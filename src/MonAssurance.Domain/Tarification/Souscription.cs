namespace MonAssurance.Domain.Tarification;

public sealed record Souscription(
    int AnneesDePermis
)
{
    public bool EstNovice()
    {
        return AnneesDePermis < 3;
    }
}
