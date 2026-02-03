namespace MonAssurance.Tests.Tarification;

using MonAssurance.Domain.Eligibilite;
using MonAssurance.Domain.Tarification;
using MonAssurance.Application.Tarification;

public sealed class TarificationTests
{
    [Fact]
    public void PrixDeBaseVoiture()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Essence"));
        var souscription = new Souscription(new AnneesDansPermis(5));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(500m), vehicule, souscription);

        Assert.Equal(new MontantEuros(500m), montant);
    }

    [Fact]
    public void PrixDeBaseMoto()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Essence"));
        var souscription = new Souscription(new AnneesDansPermis(5));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(400m), vehicule, souscription);

        Assert.Equal(new MontantEuros(400m), montant);
    }

    [Fact]
    public void PrixDeBaseTrottinette()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Électrique"));
        var souscription = new Souscription(new AnneesDansPermis(5));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(100m), vehicule, souscription);

        Assert.Equal(new MontantEuros(80m), montant);
    }

    [Fact]
    public void PrixDeBaseVelo()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Électrique"));
        var souscription = new Souscription(new AnneesDansPermis(5));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(100m), vehicule, souscription);

        Assert.Equal(new MontantEuros(80m), montant);
    }

    [Fact]
    public void ReductionVerteVoitureElectrique()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Électrique"));
        var souscription = new Souscription(new AnneesDansPermis(5));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(500m), vehicule, souscription);

        Assert.Equal(new MontantEuros(400m), montant);
    }

    [Fact]
    public void MajorationConducteurNoviceMotoThermique()
    {
        var vehicule = new VehiculeTarifiable(new Motorisation("Essence"));
        var souscription = new Souscription(new AnneesDansPermis(1));
        var service = new TarificationApplicationService();

        var montant = service.CalculerPrix(new PrixDeBase(400m), vehicule, souscription);

        Assert.Equal(new MontantEuros(600m), montant);
    }

    [Fact]
    public void MontantEuros_ExposeSaValeurPrimitive()
    {
        var montant = new MontantEuros(100m);
        Assert.Equal(100m, montant.ObtenirValeur());
    }
}
