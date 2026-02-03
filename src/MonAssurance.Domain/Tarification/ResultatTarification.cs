namespace MonAssurance.Domain.Tarification;

public sealed record ResultatTarification
{
    private MontantEuros MontantFinal { get; init; }

    private ResultatTarification(MontantEuros montantFinal)
    {
        MontantFinal = montantFinal;
    }

    public static ResultatTarification Creer(MontantEuros montantFinal)
    {
        return new ResultatTarification(montantFinal);
    }

    public decimal ObtenirMontant()
    {
        return MontantFinal.ObtenirValeur();
    }
}
