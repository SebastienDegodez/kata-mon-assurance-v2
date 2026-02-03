namespace MonAssurance.Api.Endpoints;

using Microsoft.AspNetCore.Mvc;
using MonAssurance.Application.Tarification;
using MonAssurance.Domain.Eligibilite;
using MonAssurance.Domain.Tarification;

public static class TarificationEndpoints
{
    public static void MapTarificationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/tarification", CalculerTarif)
            .WithName("CalculerTarif")
            .WithOpenApi();
    }

    private static IResult CalculerTarif(
        [FromBody] DemandeTarification demande)
    {
        TarificationApplicationService service = new();

        PrixDeBase prixDeBase = new(demande.PrixDeBase);
        VehiculeTarifiable vehicule = new(new Motorisation(demande.Motorisation));
        AnneesDansPermis annees = new(demande.AnneesPermis);
        Souscription souscription = new(annees);

        MontantEuros montant = service.CalculerPrix(prixDeBase, vehicule, souscription);

        return Results.Ok(new { montantFinal = montant.ObtenirValeur() });
    }
}

public sealed record DemandeTarification(
    decimal PrixDeBase,
    string Motorisation,
    int AnneesPermis
);
