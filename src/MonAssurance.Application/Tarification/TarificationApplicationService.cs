namespace MonAssurance.Application.Tarification;

using MonAssurance.Domain.Tarification;

public sealed class TarificationApplicationService
{
    public MontantEuros CalculerPrix(
        PrixDeBase prixDeBase,
        VehiculeTarifiable vehicule,
        Souscription souscription)
    {
        MontantEuros montant = prixDeBase.VersMonant();

        if (vehicule.Motorisation.EstVerte())
        {
            ReductionVerte reduction = vehicule.Motorisation switch
            {
                { } m when m.EstVerte() => ReductionVerte.Electrique(),
                _ => ReductionVerte.Hybride()
            };

            montant = montant.Appliquer(reduction);
        }

        if (souscription.EstNovice())
        {
            MajorationConducteurNovice majoration = MajorationConducteurNovice.Creer();
            montant = montant.Appliquer(majoration);
        }

        return montant;
    }
}
