namespace MonAssurance.Application.Tarification;

using MonAssurance.Domain.Tarification;

public sealed class TarificationApplicationService
{
    public MontantEuros CalculerPrix(
        PrixDeBase prixDeBase,
        VehiculeTarifiable vehicule,
        Souscription souscription)
    {
        MontantEuros montant = prixDeBase.VersMontant();

        montant = vehicule.AppliquerReductionEcologique(montant);

        if (souscription.EstNovice())
        {
            MajorationConducteurNovice majoration = MajorationConducteurNovice.Creer();
            montant = majoration.Appliquer(montant);
        }

        return montant;
    }
}
