using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.Recruit.Api.Core;
using SFA.DAS.Recruit.Api.Data.Repositories;
using SFA.DAS.Recruit.Api.Domain.Configuration;
using SFA.DAS.Recruit.Api.Domain.Enums;
using SFA.DAS.Recruit.Api.Models;
using SFA.DAS.Recruit.Api.Models.Mappers;
using SFA.DAS.Recruit.Api.Models.Requests.Report;
using SFA.DAS.Recruit.Api.Models.Responses.Report;
using SFA.DAS.Recruit.Api.Services;

namespace SFA.DAS.Recruit.Api.Controllers;

[ApiController]
[Route($"{RouteNames.Reports}")]
public class ReportController(
    ILogger<ReportController> logger,
    IBlobStorageService blobStorageService,
    IEventsService eventsService) : ControllerBase
{
    [HttpGet]
    [Route("{reportId:guid}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Report), StatusCodes.Status200OK)]
    public async Task<IResult> GetOne(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get report entity for report Id: {ReportId}", reportId);

            var reportEntity = await reportRepository.GetOneAsync(reportId, token);
            if (reportEntity == null) return TypedResults.NotFound();

            return TypedResults.Ok(reportEntity.ToResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get report : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }
    
    [HttpGet]
    [Route("qa/{reportId:guid}/data")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetQaReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> GetQaReportData(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get report data for report Id: {ReportId}", reportId);

            var reportEntity = await reportRepository.GetOneAsync(reportId, token);
            if (reportEntity == null)
            {
                return TypedResults.NotFound();
            }

            
            // Fallback: report predates blob storage — generate on the fly
            if (reportEntity.Type != ReportType.QaApplications)
            {
                return TypedResults.BadRequest(
                    "Incorrect report data for report type. Expected QA but was application-review");
            }
                
            var qaReports = await reportRepository.GenerateQa(reportId, token);
            return TypedResults.Ok(qaReports.ToGetQaResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get report data : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }
    
    
    [HttpGet]
    [Route("application-review/{reportId:guid}/data")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetApplicationReviewReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> GetApplicationReviewData(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get report data for report Id: {ReportId}", reportId);

            var reportEntity = await reportRepository.GetOneAsync(reportId, token);
            if (reportEntity == null) return TypedResults.NotFound();

            if (reportEntity.BlobStorageId.HasValue)
            {
                if (reportEntity.Type == ReportType.QaApplications)
                {
                    return TypedResults.BadRequest("Incorrect report data for report type. Expected application-review but was QA");
                }
                await reportRepository.IncrementReportDownloadCountAsync(reportId, token);
                var json = await blobStorageService.DownloadAsync(reportEntity.BlobStorageId.Value, token);
                var response = JsonSerializer.Deserialize<GetApplicationReviewReportResponse>(json, JsonConfig.Options);
                return TypedResults.Ok(response);
            }

            var reports = await reportRepository.Generate(reportId, token);
            return TypedResults.Ok(reports.ToGetResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get report data : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }
    [HttpGet]
    [Route("application-summary/{reportId:guid}/data")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetApplicationSummaryReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> GetApplicationSummaryData(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        logger.LogInformation("Recruit API: Received request to get report data for report Id: {ReportId}", reportId);

        var reportEntity = await reportRepository.GetOneAsync(reportId, token);
        if (reportEntity == null) return TypedResults.NotFound();

        if (!reportEntity.BlobStorageId.HasValue)
        {
            return TypedResults.Problem($"Unable to retrieve report '{reportId}' from blob storage.");
        }

        if (reportEntity.Type == ReportType.QaApplications)
        {
            return TypedResults.BadRequest("Incorrect report data for report type. Expected application-summary but was QA");
        }
        
        var json = await blobStorageService.DownloadAsync(reportEntity.BlobStorageId.Value, token);
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("reports", out _))
        {
            return TypedResults.BadRequest("Incorrect report data for report type. Expected application-summary but was application-review");
        }
        
        var summaryResponse = JsonSerializer.Deserialize<GetApplicationSummaryReportResponse>(json, JsonConfig.Options);
        await reportRepository.IncrementReportDownloadCountAsync(reportId, token);
        return TypedResults.Ok(summaryResponse);
    }

    [Obsolete("Use /application-review/{reportId:guid}/data or /qa/{reportId:guid}/data")]
    [HttpGet]
    [Route("{reportId:guid}/data")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetApplicationReviewReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(GetQaReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> GetData(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get report data for report Id: {ReportId}", reportId);

            var reportEntity = await reportRepository.GetOneAsync(reportId, token);
            if (reportEntity == null) return TypedResults.NotFound();

            if (reportEntity.BlobStorageId.HasValue)
            {
                await reportRepository.IncrementReportDownloadCountAsync(reportId, token);
                var json = await blobStorageService.DownloadAsync(reportEntity.BlobStorageId.Value, token);
                if (reportEntity.Type == ReportType.QaApplications)
                {
                    var qaResponse = JsonSerializer.Deserialize<GetQaReportResponse>(json, JsonConfig.Options);
                    return TypedResults.Ok(qaResponse);
                }
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("reports", out _))
                {
                    var summaryResponse = JsonSerializer.Deserialize<GetApplicationSummaryReportResponse>(json, JsonConfig.Options);
                    return TypedResults.Ok(summaryResponse);
                }
                var response = JsonSerializer.Deserialize<GetApplicationReviewReportResponse>(json, JsonConfig.Options);
                return TypedResults.Ok(response);
            }

            // Fallback: report predates blob storage — generate on the fly
            if (reportEntity.Type == ReportType.QaApplications)
            {
                var qaReports = await reportRepository.GenerateQa(reportId, token);
                return TypedResults.Ok(qaReports.ToGetQaResponse());
            }

            var reports = await reportRepository.Generate(reportId, token);
            return TypedResults.Ok(reports.ToGetResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get report data : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }

    [HttpGet]
    [Route($"{{ukprn:int}}/{RouteElements.Provider}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(List<Report>), StatusCodes.Status200OK)]
    public async Task<IResult> GetByUkprn(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] int ukprn,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get reports for ukprn: {Ukprn}", ukprn);
            
            var reports = await reportRepository.GetManyByUkprn(ukprn, token);

            return TypedResults.Ok(reports.Select(r => r.ToResponse()).ToList());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get reports : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(List<Report>), StatusCodes.Status200OK)]
    public async Task<IResult> GetMany(
        [FromServices] IReportRepository reportRepository,
        [FromQuery] ReportOwnerType ownerType,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to get reports for {OwnerType}", ownerType);

            var reports = await reportRepository.GetMany(ownerType, token);

            return TypedResults.Ok(reports.Select(r => r.ToResponse()).ToList());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to get reports for {OwnerType} : An error occurred", ownerType);
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }
    
    [HttpPost]
    [Route("generate/{reportId:guid}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetApplicationReviewReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> Generate(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to generate report for report Id: {ReportId}", reportId);

            var reports = await reportRepository.Generate(reportId, token);

            return TypedResults.Ok(reports.ToGetResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to generate report : An error occurred");
            await SetReportStatusToFailed(reportRepository, reportId, token);
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }

    [HttpPost]
    [Route("generate/{reportId:guid}/upload")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> Upload(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        [FromBody] PostUploadApplicationSummaryReportRequest request,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to upload enriched report for report Id: {ReportId}", reportId);

            var response = new GetApplicationSummaryReportResponse { Reports = request.Reports };
            var json = JsonSerializer.Serialize(response, JsonConfig.Options);
            var blobId = await blobStorageService.UploadAsync(json, token);

            await reportRepository.SetBlobStorageIdAsync(reportId, blobId, token);
            await reportRepository.SetStatusAsync(reportId, ReportStatus.Generated, token);

            return TypedResults.Ok();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to upload report : An error occurred");
            await SetReportStatusToFailed(reportRepository, reportId, token);
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }

    [HttpGet]
    [Route($"generate-qa/{{reportId:guid}}")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(GetQaReportResponse), StatusCodes.Status200OK)]
    public async Task<IResult> GenerateQa(
        [FromServices] IReportRepository reportRepository,
        [FromRoute, Required] Guid reportId,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to generate QA report for report Id: {ReportId}", reportId);

            var reports = await reportRepository.GenerateQa(reportId, token);

            await reportRepository.IncrementReportDownloadCountAsync(reportId, token);
            await reportRepository.SetStatusAsync(reportId, ReportStatus.Generated, token);

            return TypedResults.Ok(reports.ToGetQaResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to generate QA report : An error occurred");
            await SetReportStatusToFailed(reportRepository, reportId, token);
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Report), StatusCodes.Status201Created)]
    public async Task<IResult> Create(
        [FromServices] IReportRepository reportRepository,
        [FromBody] PostReportRequest request,
        CancellationToken token = default)
    {
        try
        {
            logger.LogInformation("Recruit API: Received request to create report for user Id: {UserId}", request.UserId);

            var result = await reportRepository.UpsertOneAsync(request.ToEntity(), token);

            await eventsService.PublishReportCreatedEvent(result.Entity);

            return TypedResults.Created($"/{RouteNames.Reports}/{result.Entity.Id}", result.Entity.ToResponse());
        }
        catch (Exception e)
        {
            logger.LogError(e, "Unable to create report : An error occurred");
            return Results.Problem(statusCode: (int)HttpStatusCode.InternalServerError);
        }
    }
    
    [HttpPost]
    [Route("cleanup")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> Cleanup([FromServices] IReportRepository reportRepository, CancellationToken cancellationToken = default)
    {
        await reportRepository.DeleteManyByAgeAsync(ReportOwnerType.Provider, ReportType.ProviderApplications, days: 7, cancellationToken);
        return TypedResults.Ok();
    }
    
    private async Task SetReportStatusToFailed(IReportRepository reportRepository, Guid reportId, CancellationToken token)
    {
        try
        {
            await reportRepository.SetStatusAsync(reportId, ReportStatus.Failed, token);
        }
        catch (Exception statusEx)
        {
            logger.LogError(statusEx, "Unable to set report status to Failed for report Id: {ReportId}", reportId);
        }
    }
}