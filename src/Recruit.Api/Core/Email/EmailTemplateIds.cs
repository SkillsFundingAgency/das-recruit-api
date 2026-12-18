namespace SFA.DAS.Recruit.Api.Core.Email;

public interface IEmailTemplateIds
{
    Guid ApplicationSharedWithEmployer { get; }
    Guid ApplicationSubmittedToEmployerDaily { get; }
    Guid ApplicationSubmittedToEmployerImmediate { get; }
    Guid ApplicationSubmittedToEmployerWeekly { get; }
    Guid ApplicationSubmittedToProviderDaily { get; }
    Guid ApplicationSubmittedToProviderImmediate { get; }
    Guid ApplicationSubmittedToProviderWeekly { get; }
    Guid EmployerVacancyApprovedByDfe { get; }
    Guid EmployerVacancyRejectedByDfe { get; }
    Guid ProviderAttachedToVacancy { get; }
    Guid ProviderVacancyApprovedByDfe { get; }
    Guid ProviderVacancyApprovedByEmployer { get; }
    Guid ProviderVacancyRejectedByDfe { get; }
    Guid ProviderVacancyRejectedByEmployer { get; }
    Guid ProviderVacancySentForEmployerReview { get; }
    Guid SharedApplicationReviewedByEmployer { get; }
    Guid VacancyWithdrawnByQa { get; }
    Guid VacancyFeedbackRequired { get; }
    Guid VacancyFeedbackRequiredBatched { get; }
}

public class ProductionEmailTemplateIds : IEmailTemplateIds
{
    public Guid ApplicationSharedWithEmployer => new("53058846-e369-4396-87b2-015c9d16360a");
    public Guid ApplicationSubmittedToEmployerDaily => new("1c8c9e72-86c1-4fd1-8020-f4fe354a6e79");
    public Guid ApplicationSubmittedToEmployerImmediate => new("e07a6992-4d17-4167-b526-2ead6fe9ad4d");
    public Guid ApplicationSubmittedToEmployerWeekly => new ("68d467ac-339c-42b4-b862-ca06e1cc66e8");
    public Guid ApplicationSubmittedToProviderDaily => new("8e38bbdc-9632-465b-95b7-01523570e517");
    public Guid ApplicationSubmittedToProviderImmediate => new("8b65443f-06b8-4cc9-a83d-5efb847db222");
    public Guid ApplicationSubmittedToProviderWeekly => new("ec70ddac-54c6-4585-adc0-d19bb25b23d9");
    public Guid EmployerVacancyApprovedByDfe => new("d8855c4f-9ce1-4870-93ff-53e609f59a51");
    public Guid EmployerVacancyRejectedByDfe => new("27acd0e9-96fe-47ec-ae33-785e00a453f8");
    public Guid ProviderAttachedToVacancy => new("ce5df943-09ad-4f6c-b10a-42584f88046d");
    public Guid ProviderVacancyApprovedByDfe => new("ee2d7ab3-7ac1-47f8-bc32-86290bda55c9");
    public Guid ProviderVacancyApprovedByEmployer => new("c35e76e7-303b-4b18-bb06-ad98cf68158d");
    public Guid ProviderVacancyRejectedByDfe => new("872e847b-77f5-44a7-b12e-4a19df969ec1");
    public Guid ProviderVacancyRejectedByEmployer => new("8df54598-fea3-45c2-83f3-cca010a6443c");
    public Guid ProviderVacancySentForEmployerReview => new("2b69c0b2-bcc0-4988-82b6-868874e5617b");
    public Guid SharedApplicationReviewedByEmployer => new("2f1b70d4-c722-4815-85a0-80a080eac642");
    public Guid VacancyWithdrawnByQa => new("fb61e9bb-cb49-49c9-8f5d-609ff9d22ac5");
    public Guid VacancyFeedbackRequired => new("157abcd6-ccf0-4aef-8158-95435391414a");
    public Guid VacancyFeedbackRequiredBatched => new("ec6d8a0a-3d19-4477-988d-fe5608e3a853");
}