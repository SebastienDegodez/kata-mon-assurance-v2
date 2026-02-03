namespace MonAssurance.Domain.Eligibilite;

public sealed record Conducteur(
    Age Age,
    AnneesDansPermis AnneesDePermis
)
{
    public ResultatEligibilite VerifierEligibilite(Vehicule vehicule)
    {
        if (!Age.EstAuMoins(vehicule.Type.AgeMinimumRequis()))
        {
            return ResultatEligibilite.Echec(ErreurEligibilite.AgeInsuffisant());
        }

        if (ExperienceInsuffisantePour(vehicule))
        {
            return ResultatEligibilite.Echec(ErreurEligibilite.ExperienceInsuffisante());
        }

        return ResultatEligibilite.Succes();
    }

    private bool ExperienceInsuffisantePour(Vehicule vehicule)
    {
        return vehicule.Puissance.EstSuperieurA(200) && !AnneesDePermis.EstAuMoins(5);
    }
};
