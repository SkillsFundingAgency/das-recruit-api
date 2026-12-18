using SFA.DAS.Recruit.Api.Core.Email;

namespace SFA.DAS.Recruit.Api.UnitTests.Core.Email;

public class WhenGettingEmailTemplateId
{
    public static readonly object[] ProductionTestCases =
    [
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSharedWithEmployer, new Guid("53058846-e369-4396-87b2-015c9d16360a") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToEmployerDaily, new Guid("1c8c9e72-86c1-4fd1-8020-f4fe354a6e79") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToEmployerImmediate, new Guid("e07a6992-4d17-4167-b526-2ead6fe9ad4d") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToEmployerWeekly, new Guid("68d467ac-339c-42b4-b862-ca06e1cc66e8") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToProviderDaily, new Guid("8e38bbdc-9632-465b-95b7-01523570e517") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToProviderImmediate, new Guid("8b65443f-06b8-4cc9-a83d-5efb847db222") },
        new object[] { (ProductionEmailTemplateIds x) => x.ApplicationSubmittedToProviderWeekly, new Guid("ec70ddac-54c6-4585-adc0-d19bb25b23d9") },
        new object[] { (ProductionEmailTemplateIds x) => x.EmployerVacancyApprovedByDfe, new Guid("d8855c4f-9ce1-4870-93ff-53e609f59a51") },
        new object[] { (ProductionEmailTemplateIds x) => x.EmployerVacancyRejectedByDfe, new Guid("27acd0e9-96fe-47ec-ae33-785e00a453f8") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderAttachedToVacancy, new Guid("ce5df943-09ad-4f6c-b10a-42584f88046d") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderVacancyApprovedByDfe, new Guid("ee2d7ab3-7ac1-47f8-bc32-86290bda55c9") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderVacancyApprovedByEmployer, new Guid("c35e76e7-303b-4b18-bb06-ad98cf68158d") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderVacancyRejectedByDfe, new Guid("872e847b-77f5-44a7-b12e-4a19df969ec1") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderVacancyRejectedByEmployer, new Guid("8df54598-fea3-45c2-83f3-cca010a6443c") },
        new object[] { (ProductionEmailTemplateIds x) => x.ProviderVacancySentForEmployerReview, new Guid("2b69c0b2-bcc0-4988-82b6-868874e5617b") },
        new object[] { (ProductionEmailTemplateIds x) => x.SharedApplicationReviewedByEmployer, new Guid("2f1b70d4-c722-4815-85a0-80a080eac642") },
        new object[] { (ProductionEmailTemplateIds x) => x.VacancyWithdrawnByQa, new Guid("fb61e9bb-cb49-49c9-8f5d-609ff9d22ac5") }
    ];
    
    [TestCaseSource(nameof(ProductionTestCases))]
    public void Then_The_Production_Template_Ids_Are_Correct(Func<ProductionEmailTemplateIds, Guid> func, Guid expectedGuid)
    {
        // arrange
        var sut = new ProductionEmailTemplateIds();

        // act
        var result = func(sut);

        // assert
        result.Should().Be(expectedGuid);

    }
}