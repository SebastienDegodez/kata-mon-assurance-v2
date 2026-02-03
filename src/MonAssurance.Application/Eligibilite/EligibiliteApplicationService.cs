namespace MonAssurance.Application.Eligibilite;

using MonAssurance.Domain.Eligibilite;

public sealed class EligibiliteApplicationService
{
    public ResultatEligibiliteApplication VerifierEligibilite(
        Conducteur conducteur,
        Vehicule vehicule)
    {
        var resultat = conducteur.VerifierEligibilite(vehicule);
        
        if (!resultat.EstSucces)
        {
            return ResultatEligibiliteApplication.Echec(TraduireErreur(resultat.Erreur!));
        }

        return ResultatEligibiliteApplication.Succes();
    }

    private MotifRefus TraduireErreur(ErreurEligibilite erreur)
    {
        return erreur switch
        {
            _ when erreur == ErreurEligibilite.AgeInsuffisant() => MotifRefus.AgeTropJeune(),
            _ when erreur == ErreurEligibilite.ExperienceInsuffisante() => MotifRefus.ManqueExperience(),
            _ => throw new InvalidOperationException("Erreur inconnue")
        };
    }
}
