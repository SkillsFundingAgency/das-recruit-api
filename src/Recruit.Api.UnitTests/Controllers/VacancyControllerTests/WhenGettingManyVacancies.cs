using Microsoft.AspNetCore.Http.HttpResults;
using SFA.DAS.Recruit.Api.Controllers;
using SFA.DAS.Recruit.Api.Data.Repositories;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Domain.Models;
using SFA.DAS.Recruit.Api.Models;
using SFA.DAS.Recruit.Api.Models.Requests;
using SFA.DAS.Recruit.Api.Models.Responses;

namespace SFA.DAS.Recruit.Api.UnitTests.Controllers.VacancyControllerTests;

[TestFixture]
internal class WhenGettingManyVacancies
{
    [Test, RecursiveMoqAutoData]
    public async Task Then_default_paging_is_used_and_the_paged_response_is_returned(
        [Frozen] Mock<IVacancyRepository> repository,
        [Greedy] VacancyController sut,
        CancellationToken token)
    {
        var paginated = new PaginatedList<VacancyShortEntity>([], 0, 1, 500);
        repository.Setup(x => x.GetMany(1, 500, token)).ReturnsAsync(paginated);

        var result = await sut.GetMany(repository.Object, new PagingParams(), token);

        repository.Verify(x => x.GetMany(1, 500, token), Times.Once);
        result.Should().BeOfType<Ok<PagedResponse<VacancySearchIndexResponse>>>();
    }
}