namespace MonAssurance.Domain.Eligibilite;

public sealed record ResultatEligibilite
{
    public bool EstSucces { get; private set; }
    
    public ErreurEligibilite? Erreur { get; private set; }

    private ResultatEligibilite(bool estSucces, ErreurEligibilite? erreur)
    {
        EstSucces = estSucces;
        Erreur = erreur;
    }

    public static ResultatEligibilite Succes()
    {
        return new ResultatEligibilite(true, null);
    }

    public static ResultatEligibilite Echec(ErreurEligibilite erreur)
    {
        return new ResultatEligibilite(false, erreur);
    }
}
