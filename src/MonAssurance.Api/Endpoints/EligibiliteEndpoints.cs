namespace MonAssurance.Api.Endpoints;

using Microsoft.AspNetCore.Mvc;
using MonAssurance.Application.Eligibilite;
using MonAssurance.Domain.Eligibilite;

public static class EligibiliteEndpoints
{
    public static void MapEligibiliteEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/eligibilite", VerifierEligibilite)
            .WithName("VerifierEligibilite")
            .WithOpenApi();
    }

    private static IResult VerifierEligibilite(
        [FromBody] DemandeEligibilite demande)
    {
        EligibiliteApplicationService service = new();

        Conducteur conducteur = new(
            new Age(demande.AgeConducteur),
            new AnneesDansPermis(demande.AnneesPermis)
        );

        Vehicule vehicule = new(
            new TypeVehicule(demande.TypeVehicule),
            new Puissance(demande.Puissance)
        );

        ResultatEligibilite resultat = service.VerifierEligibilite(conducteur, vehicule);

        return Results.Ok(resultat);
    }
}

public sealed record DemandeEligibilite(
    int AgeConducteur,
    int AnneesPermis,
    string TypeVehicule,
    int Puissance
);
