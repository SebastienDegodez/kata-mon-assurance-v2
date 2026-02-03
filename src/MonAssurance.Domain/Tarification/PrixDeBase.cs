namespace MonAssurance.Domain.Tarification;

public sealed record PrixDeBase
{
    private decimal Valeur { get; init; }

    public PrixDeBase(decimal valeur)
    {
        Valeur = valeur;
    }

    public MontantEuros VersMontant()
    {
        return new MontantEuros(Valeur);
    }
}
