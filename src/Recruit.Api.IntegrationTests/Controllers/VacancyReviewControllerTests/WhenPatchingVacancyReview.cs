using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Domain.Enums;
using SFA.DAS.Recruit.Api.Domain.Models;
using SFA.DAS.Recruit.Api.Models;
using SFA.DAS.Recruit.Api.UnitTests;
using SFA.DAS.Recruit.Contracts.ApiRequests;

namespace SFA.DAS.Recruit.Api.IntegrationTests.Controllers.VacancyReviewControllerTests;

public class WhenPatchingVacancyReview: MsSqlBaseFixture
{
    [Test]
    public async Task Then_The_VacancyReview_Is_NotFound()
    {
        // arrange
        await DbData.CreateMany<VacancyReviewEntity>(10);
        var patchDocument = new JsonPatchDocument<VacancyReview>();
        patchDocument.Add(x => x.ManualOutcome, ManualQaOutcome.Approved);
        
        // act
        var response = await Client.PatchAsJsonAsync(new PatchVacancyreviewsByIdApiRequest { Id = Guid.NewGuid() }.PatchUrl, patchDocument);

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Test]
    public async Task Patching_VacancyReference_Returns_BadRequest()
    {
        // arrange
        var vacancy = await DbData.Create<VacancyEntity>();
        var items = await DbData.CreateMany<VacancyReviewEntity>(10, x => x.ForEach(vr => vr.VacancyReference = vacancy.VacancyReference!.Value));
        
        var patchDocument = new JsonPatchDocument<VacancyReview>();
        patchDocument.Add(x => x.VacancyReference, new VacancyReference(123));
        
        // act
        var response = await Client.PatchAsJsonAsync(new PatchVacancyreviewsByIdApiRequest { Id = items[1].Id }.PatchUrl, patchDocument);
        var errors = await response.Content.ReadAsAsync<ValidationProblemDetails>();
    
        // assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        errors.Should().NotBeNull();
        errors.Errors.Should().HaveCount(1);
        errors.Errors.Should().ContainKey("/VacancyReference");
    }
    
    [Test]
    public async Task Patching_CreatedDate_Returns_BadRequest()
    {
        // arrange
        var vacancy = await DbData.Create<VacancyEntity>();
        var items = await DbData.CreateMany<VacancyReviewEntity>(10, x => x.ForEach(vr => vr.VacancyReference = vacancy.VacancyReference!.Value));
    
        var patchDocument = new JsonPatchDocument<VacancyReview>();
        patchDocument.Add(x => x.CreatedDate, DateTime.Now);
        
        // act
        var response = await Client.PatchAsJsonAsync(new PatchVacancyreviewsByIdApiRequest { Id = items[1].Id }.PatchUrl, patchDocument);
        var errors = await response.Content.ReadAsAsync<ValidationProblemDetails>();
    
        // assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        errors.Should().NotBeNull();
        errors.Errors.Should().HaveCount(1);
        errors.Errors.Should().ContainKey("/CreatedDate");
    }
    
    [Test]
    public async Task Then_The_VacancyReview_Is_Patched()
    {
        // arrange - some gymnastics because the mock isn't stateful or a proper DbSet
        var vacancy = await DbData.Create<VacancyEntity>();
        var items = await DbData.CreateMany<VacancyReviewEntity>(10, x => x.ForEach(vr =>
        {
            vr.VacancyReference = vacancy.VacancyReference!.Value;
            vr.AutomatedQaOutcomeIndicators = "[]";
            vr.ManualQaEditFieldIndicators = null;
        }));
        
        var expected = items[new Random().Next(items.Count)];
        
        var patchDocument = new JsonPatchDocument<VacancyReview>();
        patchDocument.Add(x => x.ManualOutcome, ManualQaOutcome.Approved);
        
        // act
        var response = await Client.PatchAsJsonAsync(new PatchVacancyreviewsByIdApiRequest { Id = expected.Id }.PatchUrl, patchDocument);
    
        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var patchedVacancy = await DbData.Get<VacancyReviewEntity>(expected.Id);
        patchedVacancy.Should().NotBeNull();
        patchedVacancy.ManualOutcome.Should().Be(ManualQaOutcome.Approved);
    }
}