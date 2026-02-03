namespace MonAssurance.Domain.Tarification;

using MonAssurance.Domain.Eligibilite;

public sealed record Souscription(
    AnneesDansPermis AnneesDansPermis
)
{
    public bool EstNovice()
    {
        return AnneesDansPermis.EstMoinsQue(3);
    }
}
