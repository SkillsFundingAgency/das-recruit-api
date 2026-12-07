using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using SFA.DAS.Recruit.Api.Controllers;
using SFA.DAS.Recruit.Api.Data.Repositories;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Domain.Enums;
using SFA.DAS.Recruit.Api.Domain.Models;
using SFA.DAS.Recruit.Api.Models.Responses.Report;
using SFA.DAS.Recruit.Api.Services;

namespace SFA.DAS.Recruit.Api.UnitTests.Controllers.ReportControllerTests;

[TestFixture]
internal class WhenGettingQaReportData
{
    [Test, RecursiveMoqAutoData]
    public async Task Then_The_Qa_Report_Is_Generated_And_Returned(
        Guid reportId,
        ReportEntity reportEntity,
        List<QaReport> reports,
        Mock<IReportRepository> repository,
        [Frozen] Mock<IBlobStorageService> blobStorageService,
        [Greedy] ReportController sut,
        CancellationToken token)
    {
        // arrange
        reportEntity.Id = reportId;
        reportEntity.Type = ReportType.QaApplications;
        reportEntity.DynamicCriteria = JsonConvert.SerializeObject(new ReportCriteria
        {
            FromDate = DateTime.UtcNow.AddDays(-1),
            ToDate = DateTime.UtcNow.AddDays(1)
        });

        repository
            .Setup(x => x.GetOneAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reportEntity);
        repository
            .Setup(x => x.GenerateQa(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reports);

        // act
        var result = await sut.GetQaReportData(repository.Object, reportId, token);
        var payload = (result as Ok<GetQaReportResponse>)?.Value;

        // assert
        repository.Verify(x => x.GenerateQa(reportId, It.IsAny<CancellationToken>()), Times.Once());
        repository.Verify(x => x.Generate(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never());
        payload.Should().NotBeNull();
        payload!.QaReports.Should().BeEquivalentTo(reports, options => options.ExcludingMissingMembers());
    }

    [Test, RecursiveMoqAutoData]
    public async Task Then_When_Report_Is_Not_Qa_Returns_Bad_Request(
        Guid reportId,
        ReportEntity reportEntity,
        Mock<IReportRepository> repository,
        [Frozen] Mock<IBlobStorageService> blobStorageService,
        [Greedy] ReportController sut,
        CancellationToken token)
    {
        // arrange
        reportEntity.Id = reportId;
        reportEntity.Type = ReportType.ProviderApplications;

        repository
            .Setup(x => x.GetOneAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reportEntity);

        // act
        var result = await sut.GetQaReportData(repository.Object, reportId, token);

        // assert
        result.Should().BeOfType<BadRequest<string>>();
        repository.Verify(x => x.GenerateQa(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never());
        repository.Verify(x => x.Generate(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Test, RecursiveMoqAutoData]
    public async Task Then_When_Report_Not_Found_Returns_Not_Found(
        Guid reportId,
        Mock<IReportRepository> repository,
        [Frozen] Mock<IBlobStorageService> blobStorageService,
        [Greedy] ReportController sut,
        CancellationToken token)
    {
        // arrange
        repository
            .Setup(x => x.GetOneAsync(reportId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ReportEntity?)null);

        // act
        var result = await sut.GetQaReportData(repository.Object, reportId, token);

        // assert
        result.Should().BeOfType<NotFound>();
        repository.Verify(x => x.GenerateQa(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Test, RecursiveMoqAutoData]
    public async Task Then_A_500_Is_Returned_When_An_Exception_Is_Thrown(
        Guid reportId,
        Mock<IReportRepository> repository,
        [Frozen] Mock<IBlobStorageService> blobStorageService,
        [Greedy] ReportController sut,
        CancellationToken token)
    {
        // arrange
        repository
            .Setup(x => x.GetOneAsync(reportId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Something went wrong"));

        // act
        var result = await sut.GetQaReportData(repository.Object, reportId, token);

        // assert
        result.Should().BeOfType<ProblemHttpResult>();
        (result as ProblemHttpResult)!.ProblemDetails.Status.Should().Be(500);
    }
}
