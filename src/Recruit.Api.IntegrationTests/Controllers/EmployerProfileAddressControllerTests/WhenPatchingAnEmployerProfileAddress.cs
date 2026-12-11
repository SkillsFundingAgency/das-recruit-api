using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Models;
using SFA.DAS.Recruit.Contracts.ApiRequests;

namespace SFA.DAS.Recruit.Api.IntegrationTests.Controllers.EmployerProfileAddressControllerTests;

public class WhenPatchingAnEmployerProfileAddress: MsSqlBaseFixture
{
    [Test, RecursiveMoqAutoData]
    public async Task Then_The_Profile_Is_Patched(
        EmployerProfileAddressEntity entity,
        int id,
        string addressLine1,
        string postcode)
    {
        // arrange
        var employerProfile = await DbData.Create<EmployerProfileEntity>(x => x.Addresses.ForEach(o => o.Id = 0));
        var expected = employerProfile.Addresses[new Random().Next(employerProfile.Addresses.Count)];
        
        var patchDocument = new JsonPatchDocument<EmployerProfileAddress>();
        patchDocument.Replace(x => x.AddressLine1, addressLine1);
        patchDocument.Replace(x => x.Postcode, postcode);
        var request = new PatchEmployerProfilesByAccountLegalEntityIdAddressesByIdApiRequest
        {
            Id = expected.Id,
            AccountLegalEntityId = employerProfile.AccountLegalEntityId
        };

        // act
        var response = await Client.PatchAsJsonAsync(request.PatchUrl, patchDocument);
        
        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var patchedEntity = await DbData.Get<EmployerProfileAddressEntity>(expected.Id);
        patchedEntity.Should().NotBeNull();
        patchedEntity.AddressLine1.Should().Be(addressLine1);
        patchedEntity.Postcode.Should().Be(postcode);
    }
}