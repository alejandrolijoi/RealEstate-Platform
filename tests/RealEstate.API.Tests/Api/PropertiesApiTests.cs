using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate.API.Domain.Properties;
using RealEstate.API.Features.Properties;

namespace RealEstate.API.Tests.Api;

[Collection("api")]
public sealed class PropertiesApiTests(ApiFixture fixture)
{
    private HttpClient Client => fixture.Client;

    [Fact]
    public async Task List_returns_only_published_properties_ordered_by_creation_desc()
    {
        var response = await Client.GetAsync("/api/v1/properties");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(response);

        Assert.Equal(3, page.Total);
        Assert.Equal(1, page.Page);
        Assert.Equal(20, page.PageSize);
        Assert.Equal(
            ["Oficina en microcentro", "Departamento en alquiler en Córdoba", "Casa en Palermo"],
            page.Items.Select(item => item.Title));
        Assert.DoesNotContain(page.Items, item => item.Id == fixture.DraftHouseId);
    }

    [Fact]
    public async Task List_filters_by_operation_type_and_city()
    {
        var rented = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(
            await Client.GetAsync("/api/v1/properties?operation=rent"));
        Assert.Equal(1, rented.Total);
        Assert.Equal(fixture.PublishedRentApartmentId, Assert.Single(rented.Items).Id);

        var houses = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(
            await Client.GetAsync("/api/v1/properties?type=house"));
        Assert.Equal(1, houses.Total);
        Assert.Equal(fixture.PublishedHouseId, Assert.Single(houses.Items).Id);

        var buenosAires = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(
            await Client.GetAsync("/api/v1/properties?city=buenos%20aires"));
        Assert.Equal(2, buenosAires.Total);
        Assert.All(buenosAires.Items, item => Assert.Equal("Buenos Aires", item.City));
    }

    [Fact]
    public async Task List_paginates_results()
    {
        var firstPage = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(
            await Client.GetAsync("/api/v1/properties?page=1&pageSize=2"));
        Assert.Equal(3, firstPage.Total);
        Assert.Equal(2, firstPage.Items.Count);
        Assert.Equal("Oficina en microcentro", firstPage.Items[0].Title);

        var secondPage = await TestJson.ReadAsync<PagedResponse<PropertySummaryResponse>>(
            await Client.GetAsync("/api/v1/properties?page=2&pageSize=2"));
        Assert.Equal(3, secondPage.Total);
        var last = Assert.Single(secondPage.Items);
        Assert.Equal("Casa en Palermo", last.Title);
    }

    [Fact]
    public async Task List_rejects_invalid_query_parameters_with_validation_problem()
    {
        var response = await Client.GetAsync("/api/v1/properties?operation=foo&type=bar&page=0&pageSize=500");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await TestJson.ReadAsync<HttpValidationProblemDetails>(response);
        Assert.Equal(400, problem.Status);
        Assert.Contains("operation", problem.Errors.Keys);
        Assert.Contains("type", problem.Errors.Keys);
        Assert.Contains("page", problem.Errors.Keys);
        Assert.Contains("pageSize", problem.Errors.Keys);
    }

    [Fact]
    public async Task Get_returns_published_property_detail()
    {
        var response = await Client.GetAsync($"/api/v1/properties/{fixture.PublishedHouseId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var detail = await TestJson.ReadAsync<PropertyDetailResponse>(response);
        Assert.Equal(fixture.PublishedHouseId, detail.Id);
        Assert.Equal("Casa en Palermo", detail.Title);
        Assert.Equal(PropertyOperation.Sale, detail.Operation);
        Assert.Equal(PropertyType.House, detail.Type);
        Assert.Equal(25_000_000_000, detail.PriceCents);
        Assert.Equal("ARS", detail.Currency);
        Assert.Equal("Calle Falsa 123", detail.AddressLine);
        Assert.Equal(220m, detail.TotalAreaM2);
        Assert.Equal(180m, detail.CoveredAreaM2);
    }

    [Fact]
    public async Task Get_returns_404_problem_for_draft_and_missing_properties()
    {
        var draftResponse = await Client.GetAsync($"/api/v1/properties/{fixture.DraftHouseId}");
        Assert.Equal(HttpStatusCode.NotFound, draftResponse.StatusCode);
        var draftProblem = await TestJson.ReadAsync<ProblemDetails>(draftResponse);
        Assert.Equal(404, draftProblem.Status);
        Assert.Equal("Propiedad no encontrada", draftProblem.Title);

        var missingResponse = await Client.GetAsync($"/api/v1/properties/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Fact]
    public async Task Get_rejects_non_guid_id()
    {
        var response = await Client.GetAsync("/api/v1/properties/no-es-un-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Health_live_is_healthy()
    {
        var response = await Client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_ready_is_healthy_when_database_is_reachable()
    {
        var response = await Client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
