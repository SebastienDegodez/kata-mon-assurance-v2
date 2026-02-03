namespace MonAssurance.Domain.Eligibilite;

public sealed record ErreurEligibilite
{
    private string Code { get; init; }

    private ErreurEligibilite(string code)
    {
        Code = code;
    }

    public static ErreurEligibilite AgeInsuffisant()
    {
        return new ErreurEligibilite("AGE_INSUFFISANT");
    }

    public static ErreurEligibilite ExperienceInsuffisante()
    {
        return new ErreurEligibilite("EXPERIENCE_INSUFFISANTE");
    }
}
