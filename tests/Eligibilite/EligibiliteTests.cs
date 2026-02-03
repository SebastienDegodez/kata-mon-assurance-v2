namespace MonAssurance.Tests.Eligibilite;

using MonAssurance.Domain.Eligibilite;
using MonAssurance.Application.Eligibilite;

public sealed class EligibiliteTests
{
    [Fact]
    public void RefusMineurPourVoiture()
    {
        var conducteur = new Conducteur(new Age(15), new AnneesDansPermis(0));
        var vehicule = new Vehicule(new TypeVehicule("Voiture"), new Puissance(0));
        var service = new EligibiliteApplicationService();

        var resultat = service.VerifierEligibilite(conducteur, vehicule);

        Assert.Equal(ResultatEligibiliteApplication.Echec(MotifRefus.AgeTropJeune()), resultat);
    }

    [Fact]
    public void AccepteTrottinetteA16Ans()
    {
        var conducteur = new Conducteur(new Age(16), new AnneesDansPermis(0));
        var vehicule = new Vehicule(new TypeVehicule("Trottinette électrique"), new Puissance(0));
        var service = new EligibiliteApplicationService();

        var resultat = service.VerifierEligibilite(conducteur, vehicule);

        Assert.Equal(ResultatEligibiliteApplication.Succes(), resultat);
    }

    [Fact]
    public void RefuseMotoPuissantePourJeunePermis()
    {
        var conducteur = new Conducteur(new Age(25), new AnneesDansPermis(2));
        var vehicule = new Vehicule(new TypeVehicule("Moto"), new Puissance(250));
        var service = new EligibiliteApplicationService();

        var resultat = service.VerifierEligibilite(conducteur, vehicule);

        Assert.Equal(ResultatEligibiliteApplication.Echec(MotifRefus.ManqueExperience()), resultat);
    }

    [Fact]
    public void AccepteMotoPuissanteAvec5AnsPermis()
    {
        var conducteur = new Conducteur(new Age(25), new AnneesDansPermis(5));
        var vehicule = new Vehicule(new TypeVehicule("Moto"), new Puissance(250));
        var service = new EligibiliteApplicationService();

        var resultat = service.VerifierEligibilite(conducteur, vehicule);

        Assert.Equal(ResultatEligibiliteApplication.Succes(), resultat);
    }

    [Fact]
    public void AccepteMajeurPourVoiture()
    {
        var conducteur = new Conducteur(new Age(18), new AnneesDansPermis(0));
        var vehicule = new Vehicule(new TypeVehicule("Voiture"), new Puissance(0));
        var service = new EligibiliteApplicationService();

        var resultat = service.VerifierEligibilite(conducteur, vehicule);

        Assert.Equal(ResultatEligibiliteApplication.Succes(), resultat);
    }
}
