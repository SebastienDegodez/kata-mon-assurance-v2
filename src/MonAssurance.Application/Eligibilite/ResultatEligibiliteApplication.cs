namespace MonAssurance.Application.Eligibilite;

public sealed record ResultatEligibiliteApplication
{
    public bool EstSucces { get; private set; }
    
    public MotifRefus? Motif { get; private set; }

    private ResultatEligibiliteApplication(bool estSucces, MotifRefus? motif)
    {
        EstSucces = estSucces;
        Motif = motif;
    }

    public static ResultatEligibiliteApplication Succes()
    {
        return new ResultatEligibiliteApplication(true, null);
    }

    public static ResultatEligibiliteApplication Echec(MotifRefus motif)
    {
        return new ResultatEligibiliteApplication(false, motif);
    }
}
