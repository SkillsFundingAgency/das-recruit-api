-- Notes:
-- text fields sizes are set to their current validation maximums, unless otherwise noted

CREATE TABLE dbo.[Vacancy] (
    [Id]	                                    uniqueidentifier    NOT NULL default NEWSEQUENTIALID(),
    [VacancyReference]                          bigint              NULL, -- default next value for VacancyReference,
    [AccountId]                                 bigint              NULL, -- converted from EmployerAccountId e.g. MEZSGQ
    [Status]                                    nvarchar(20)        NOT NULL default 'Draft', -- max is currently 9 chars
    [ApprenticeshipType]                        nvarchar(30)        NOT NULL default 'Standard', -- max is currently 10 chars
    [Title]                                     nvarchar(200)       NULL, -- validation max current is 100
    [OwnerType]                                 nvarchar(20)        NOT NULL, -- max is currently 8 chars
    [SourceOrigin]                              nvarchar(20)        NULL, -- max is currently 12 chars
    [SourceType]                                nvarchar(20)        NULL, -- max is currently 9 chars
    [SourceVacancyReference]                    bigint              NULL,
    [ArchiveType]                               nvarchar(20)        NULL, -- max is currently 12 chars
    [ApprovedDate]                              datetime            NULL,
    [CreatedDate]                               datetime            NOT NULL default CURRENT_TIMESTAMP,
    [LastUpdatedDate]                           datetime            NULL,
    [SubmittedDate]                             datetime            NULL,
    [ReviewRequestedDate]                       datetime            NULL,
    [ClosedDate]                                datetime            NULL,
    [DeletedDate]                               datetime            NULL,
    [LiveDate]                                  datetime            NULL,
    [StartDate]                                 datetime            NULL,
    [ClosingDate]                               datetime            NULL,
    [ArchivedDate]                              datetime            NULL,
    [SubmittedByUserId]                         uniqueidentifier    NULL,
    [ReviewRequestedByUserId]                   uniqueidentifier    NULL,
    [ArchivedByUserId]                          uniqueidentifier    NULL,
    [ReviewCount]                               int                 NOT NULL default 0,
    [ApplicationUrl]                            nvarchar(2000)      NULL, -- validation currently allows 2000
    [ApplicationMethod]                         nvarchar(50)        NULL, -- max is currently 30 chars
    [ApplicationInstructions]                   nvarchar(1000)      NULL,
    [ShortDescription]                          nvarchar(max)       NULL,
    [Description]                               nvarchar(max)       NULL,
    [AnonymousReason]                           nvarchar(1000)      NULL,
    [DisabilityConfident]                       bit                 NULL,
    [ContactName]                               nvarchar(100)       NULL,
    [ContactEmail]                              nvarchar(100)       NULL,
    [ContactPhone]                              nvarchar(20)        NULL,
    [EmployerDescription]                       nvarchar(max)       NULL,
    [EmployerLocations]                         nvarchar(max)       NULL,
    [EmployerLocationOption]                    nvarchar(30)        NULL, -- max is currently 17 chars
    [EmployerLocationInformation]               nvarchar(500)       NULL,
    [EmployerName]                              nvarchar(100)       NULL,
    [EmployerNameOption]                        nvarchar(30)        NULL, -- max is currently 14 chars
    [EmployerRejectedReason]                    nvarchar(200)       NULL,
    [LegalEntityName]                           nvarchar(100)       NULL,
    [EmployerWebsiteUrl]                        nvarchar(100)       NULL,
    [GeoCodeMethod]                             nvarchar(30)        NULL, -- max is currently 18 chars
    [AccountLegalEntityId]                      bigint              NULL,
    [NumberOfPositions]                         int                 NULL,
    [OutcomeDescription]                        nvarchar(max)       NULL,
    [ProgrammeId]                               nvarchar(20)        NULL,
    [Skills]                                    nvarchar(max)       NULL, -- json serialised
    [Qualifications]                            nvarchar(max)       NULL, -- json serialised
    [ThingsToConsider]                          nvarchar(max)       NULL,
    [TrainingDescription]                       nvarchar(max)       NULL,
    [AdditionalTrainingDescription]             nvarchar(max)       NULL,
    [Ukprn]                                     int                 NULL,
    [TrainingProvider_Name]                     nvarchar(100)       NULL,
    [TrainingProvider_Address]                  nvarchar(500)       NULL,
    [Wage_Duration]                             int                 NULL,
    [Wage_DurationUnit]                         nvarchar(10)        NULL,
    [Wage_WorkingWeekDescription]               nvarchar(1000)      NULL,
    [Wage_WeeklyHours]                          decimal(18,2)       NULL,
    [Wage_WageType]                             nvarchar(40)        NULL, -- max is currently 33 chars
    [Wage_FixedWageYearlyAmount]                decimal(18,2)       NULL,
    [Wage_WageAdditionalInformation]            nvarchar(2000)      NULL,
    [Wage_CompanyBenefitsInformation]           nvarchar(2000)      NULL,
    [ClosureReason]                             nvarchar(30)        NULL, -- max is currently 21 chars
    [TransferInfo]                              nvarchar(500)       NULL, -- json serialise
    [AdditionalQuestion1]                       nvarchar(500)       NULL,
    [AdditionalQuestion2]                       nvarchar(500)       NULL,
    [HasSubmittedAdditionalQuestions]           bit                 NULL,
    [HasChosenProviderContactDetails]           bit                 NULL,
    [HasOptedToAddQualifications]               bit                 NULL,
    [EmployerReviewFieldIndicators]             nvarchar(max)       NULL, -- json serialised
    [ProviderReviewFieldIndicators]             nvarchar(max)       NULL, -- json serialised

    CONSTRAINT [PK_Vacancy] PRIMARY KEY (Id),
    INDEX [IX_Vacancy_VacancyReference] UNIQUE NONCLUSTERED(VacancyReference) WHERE VacancyReference IS NOT NULL,

    INDEX [IX_Vacancy_Live_ClosingDate] NONCLUSTERED(Status, ClosingDate) INCLUDE (NumberOfPositions) WHERE Status = 'Live',
       
    INDEX [IX_Vacancy_Account_Owner_Status] NONCLUSTERED(AccountId, OwnerType, Status) INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ApplicationMethod], [ApprenticeshipType], [CreatedDate], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions],[Ukprn]) WHERE OwnerType = 'Employer',
    INDEX [IX_Vacancy_Ukprn_Owner_Status] NONCLUSTERED(Ukprn, OwnerType, Status) INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ApplicationMethod], [ApprenticeshipType], [CreatedDate], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions],[AccountId])  WHERE OwnerType = 'Provider',
    
    --Dashboard alerts
    INDEX [IX_Vacancy_Account_Owner_Status_TransferInfo] NONCLUSTERED(AccountId, OwnerType, Status, TransferInfo) INCLUDE(Ukprn) WHERE TransferInfo IS NOT null AND OwnerType = 'Employer' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Account_Owner_TransferInfo] NONCLUSTERED(AccountId, OwnerType, TransferInfo) INCLUDE(Ukprn, Status) WHERE TransferInfo IS NOT null AND OwnerType = 'Employer' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Ukprn_Owner_Status_TransferInfo] NONCLUSTERED(Ukprn, OwnerType, TransferInfo) INCLUDE(AccountId, Status) WHERE TransferInfo IS NOT null AND OwnerType = 'Provider' AND DeletedDate IS null,
    
    --Dashboard alerts
    INDEX [IX_Vacancy_Account_Owner_Status_ClosingDate] NONCLUSTERED(AccountId, OwnerType, Status, ClosingDate) WHERE OwnerType = 'Employer' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Ukprn_Owner_Status_ClosingDate] NONCLUSTERED(Ukprn, OwnerType, Status, ClosingDate)  WHERE OwnerType = 'Provider' AND DeletedDate IS null,
    INDEX [IX_Vacancy_AccountId_ClosureReason_OwnerType_ClosedDate] NONCLUSTERED([AccountId], [ClosureReason], [OwnerType], [ClosedDate]) INCLUDE([VacancyReference], [Title], [Ukprn],[TransferInfo], [Status]) WHERE OwnerType = 'Employer' AND DeletedDate IS null,
    INDEX [IX_Vacancy_AccountId_ClosureReason_OwnerType_ClosedDate_Status] NONCLUSTERED([AccountId], [ClosureReason], [OwnerType], [ClosedDate],[Status]) INCLUDE([VacancyReference], [Title], [Ukprn],[TransferInfo]) WHERE OwnerType = 'Employer' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Ukprn_ClosureReason_OwnerType_ClosedDate] NONCLUSTERED([Ukprn], [ClosureReason], [OwnerType], [ClosedDate]) INCLUDE([VacancyReference], [Title], [AccountId],[TransferInfo], [Status]) WHERE OwnerType = 'Provider' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Ukprn_ClosureReason_OwnerType_ClosedDate_Status] NONCLUSTERED([Ukprn], [ClosureReason], [OwnerType], [ClosedDate],[Status]) INCLUDE([VacancyReference], [Title], [AccountId],[TransferInfo]) WHERE OwnerType = 'Provider' AND DeletedDate IS null,
    
    
    -- Provider vacancy list
    INDEX [IX_Vacancy_Ukprn_CreatedDate_Provider_NotDeleted] NONCLUSTERED(Ukprn, CreatedDate DESC) INCLUDE([OwnerType], [Status], [Title], [VacancyReference], [ClosingDate], [ClosedDate], [ApplicationMethod], [ApprenticeshipType], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions], [SourceOrigin]) WHERE OwnerType = 'Provider' AND DeletedDate IS null,
    INDEX [IX_Vacancy_Account_Owner] NONCLUSTERED(AccountId, OwnerType) INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ClosedDate], [ApplicationMethod], [ApprenticeshipType], [CreatedDate], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions], [Status], [Ukprn])  WHERE OwnerType = 'Employer' AND DeletedDate IS null,
    
    INDEX [IX_Vacancy_AccountId_OwnerType_Status_CreatedDate] NONCLUSTERED(AccountId, OwnerType, Status, CreatedDate DESC) INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ApplicationMethod], [ApprenticeshipType], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions],[Ukprn]),
    INDEX [IX_Vacancy_Ukprn_OwnerType_Status_CreatedDate] NONCLUSTERED(Ukprn, OwnerType, Status, CreatedDate DESC) INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ApplicationMethod], [ApprenticeshipType], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions]),
    
    -- Employer vacancy list: not filtered on OwnerType as the 'All' filter also returns provider vacancies in Review
    INDEX [IX_Vacancy_AccountId_CreatedDate_NotDeleted] NONCLUSTERED(AccountId, CreatedDate DESC) INCLUDE([OwnerType], [Status], [Title], [VacancyReference], [ClosingDate], [ClosedDate], [ApplicationMethod], [ApprenticeshipType], [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions], [Ukprn], [SourceOrigin]) WHERE DeletedDate IS null,
    INDEX [IX_Vacancy_ProviderReview] NONCLUSTERED(AccountId, CreatedDate DESC)  INCLUDE([Id], [Title], [VacancyReference], [ClosingDate], [ClosedDate], [ApplicationMethod], [ApprenticeshipType],  [LegalEntityName], [TransferInfo], [HasSubmittedAdditionalQuestions], [Status], [OwnerType],[Ukprn]) WHERE OwnerType = 'Provider' AND Status = 'Review' AND DeletedDate IS null,
    
    INDEX [IX_Vacancy_Search_Provider] NONCLUSTERED([OwnerType], [Ukprn], [Status]) INCLUDE ([LegalEntityName], [Title], [VacancyReference]),
    INDEX [IX_Vacancy_Search_Employer] NONCLUSTERED([OwnerType], [AccountId], [Status]) INCLUDE ([LegalEntityName], [Title], [VacancyReference]),
    INDEX [IX_Vacancy_Report_Provider] NONCLUSTERED([Ukprn], [Status]) INCLUDE ([Title], [EmployerName], [ApprenticeshipType], [EmployerLocationOption], [ProgrammeId], [TrainingProvider_Name], [ClosingDate], [VacancyReference]) WHERE Status IN ('Live','Closed') AND OwnerType = 'Provider' AND DeletedDate IS null,
    
    INDEX [IX_Vacancy_List_Provider] NONCLUSTERED([DeletedDate], [OwnerType], [Ukprn], [Status]) INCLUDE ([ApplicationMethod], [ApprenticeshipType], [ClosingDate], [ClosedDate], [CreatedDate], [HasSubmittedAdditionalQuestions], [LegalEntityName], [Title], [TransferInfo], [VacancyReference]) Where OwnerType = 'Provider' AND DeletedDate IS null,
    INDEX [IX_Vacancy_List_Employer] NONCLUSTERED([DeletedDate], [OwnerType], [AccountId], [Status]) INCLUDE ([ApplicationMethod], [ApprenticeshipType], [ClosingDate], [ClosedDate], [CreatedDate], [HasSubmittedAdditionalQuestions], [LegalEntityName], [Title], [TransferInfo], [VacancyReference]) Where OwnerType = 'Employer' AND DeletedDate IS null,

    -- Background jobs for close/archive/delete stale vacancies
    INDEX [IX_Vacancy_DeletedDate_Status_ClosedDate] NONCLUSTERED([DeletedDate], [Status], [ClosedDate]) INCLUDE ([VacancyReference], [ClosingDate], [CreatedDate], [OwnerType]),
    -- Transfer info lookups by account
    INDEX [IX_Vacancy_AccountId_OwnerType_Status_Transfer] NONCLUSTERED([AccountId], [OwnerType], [Status]) INCLUDE ([TransferInfo], [Ukprn]) WHERE TransferInfo IS NOT null AND DeletedDate IS null
    )