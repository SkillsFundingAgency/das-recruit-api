using SFA.DAS.Recruit.Api.Data;
using SFA.DAS.Recruit.Api.Data.Repositories;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Domain.Enums;
using SFA.DAS.Recruit.Api.UnitTests.Data.DatabaseMock;

namespace SFA.DAS.Recruit.Api.UnitTests.Data.Repositories.VacancyRepositoryTests;

[TestFixture]
internal class WhenGettingManyVacancies
{
    [Test, RecursiveMoqAutoData]
    public async Task Then_archived_and_rejected_vacancies_are_excluded(
        [Frozen] Mock<IRecruitDataContext> context,
        [Greedy] VacancyRepository sut,
        CancellationToken token)
    {
        var data = new List<VacancyEntity>
        {
            new() { VacancyReference = 101, Status = VacancyStatus.Live, OwnerType = OwnerType.Employer, Title = "Live vacancy" },
            new() { VacancyReference = 102, Status = VacancyStatus.Closed, OwnerType = OwnerType.Provider, Title = "Closed vacancy" },
            new() { Status = VacancyStatus.Archived },
            new() { Status = VacancyStatus.Rejected }
        };
        context.Setup(x => x.VacancyEntities).ReturnsDbSet(data);

        var result = await sut.GetMany(1, 10, token);

        result.TotalCount.Should().Be(2);
        result.Items.Select(x => x.Status).Should().BeEquivalentTo([VacancyStatus.Live, VacancyStatus.Closed]);
        result.Items.Select(x => x.Title).Should().BeEquivalentTo(["Live vacancy", "Closed vacancy"]);
    }

    [Test, RecursiveMoqAutoData]
    public async Task Then_results_are_ordered_by_closing_date_descending_and_paginated(
        [Frozen] Mock<IRecruitDataContext> context,
        [Greedy] VacancyRepository sut,
        CancellationToken token)
    {
        var earliest = new VacancyEntity { VacancyReference = 101, OwnerType = OwnerType.Employer, Status = VacancyStatus.Live, ClosingDate = new DateTime(2026, 1, 1) };
        var middle = new VacancyEntity { VacancyReference = 102, OwnerType = OwnerType.Employer, Status = VacancyStatus.Live, ClosingDate = new DateTime(2026, 2, 1) };
        var latest = new VacancyEntity { VacancyReference = 103, OwnerType = OwnerType.Employer, Status = VacancyStatus.Live, ClosingDate = new DateTime(2026, 3, 1) };
        context.Setup(x => x.VacancyEntities).ReturnsDbSet([earliest, middle, latest]);

        var result = await sut.GetMany(2, 1, token);

        result.TotalCount.Should().Be(3);
        result.PageIndex.Should().Be(2);
        result.PageSize.Should().Be(1);
        result.Items.Should().ContainSingle().Which.VacancyReference.Should().Be(102);
    }

    [Test, RecursiveMoqAutoData]
    public async Task Then_page_and_page_size_are_clamped_to_one(
        [Frozen] Mock<IRecruitDataContext> context,
        [Greedy] VacancyRepository sut,
        CancellationToken token)
    {
        var entity = new VacancyEntity { VacancyReference = 101, OwnerType = OwnerType.Employer, Status = VacancyStatus.Live };
        context.Setup(x => x.VacancyEntities).ReturnsDbSet(new[] { entity });

        var result = await sut.GetMany(0, 0, token);

        result.PageIndex.Should().Be(1);
        result.PageSize.Should().Be(1);
        result.Items.Should().ContainSingle().Which.VacancyReference.Should().Be(101);
    }
}
