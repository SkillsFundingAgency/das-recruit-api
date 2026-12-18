using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson.Operations;
using SFA.DAS.Recruit.Api.Controllers;
using SFA.DAS.Recruit.Api.Data.Models;
using SFA.DAS.Recruit.Api.Data.Repositories;
using SFA.DAS.Recruit.Api.Domain.Entities;
using SFA.DAS.Recruit.Api.Models;

namespace SFA.DAS.Recruit.Api.UnitTests.Controllers.EmployerProfileAddressControllerTests;

public class WhenPatchingAnEmployerProfileAddress
{
    [Test, MoqAutoData]
    public async Task Then_The_Profile_Is_NotFound(
        long accountLegalEntityId,
        int id,
        Mock<IEmployerProfileAddressRepository> repository,
        [Greedy] EmployerProfileAddressController sut,
        CancellationToken token)
    {
        // arrange
        var patchRequest = new JsonPatchDocument<EmployerProfileAddress>();
        repository
            .Setup(x => x.GetOneAsync(It.IsAny<EmployerProfileAddressKey>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        // act
        var result = await sut.PatchOne(repository.Object, accountLegalEntityId, id, patchRequest, token);
        
        // assert
        repository.Verify(x => x.GetOneAsync(ItIs.EquivalentTo(new EmployerProfileAddressKey(accountLegalEntityId, id)), token), Times.Once());
        repository.Verify(x => x.UpsertOneAsync(It.IsAny<EmployerProfileAddressEntity>(), It.IsAny<CancellationToken>()), Times.Never());
        result.Should().BeOfType<NotFound>();
    }
    
    [Test, RecursiveMoqAutoData]
    public async Task Then_Invalid_Updates_Returns_BadRequest(
        EmployerProfileAddressEntity entity,
        long accountLegalEntityId,
        int id,
        Mock<IEmployerProfileAddressRepository> repository,
        [Greedy] EmployerProfileAddressController sut,
        CancellationToken token)
    {
        // arrange
        var patchRequest = new JsonPatchDocument<EmployerProfileAddress>();
        patchRequest.Operations.Add(new Operation<EmployerProfileAddress>("replace", "/Foo", null, "A new value"));
        repository.Setup(x => x.GetOneAsync(It.IsAny<EmployerProfileAddressKey>(), It.IsAny<CancellationToken>())).ReturnsAsync(entity);

        // act
        var result = await sut.PatchOne(repository.Object, accountLegalEntityId, id, patchRequest, token);
        
        // assert
        repository.Verify(x => x.GetOneAsync(ItIs.EquivalentTo(new EmployerProfileAddressKey(accountLegalEntityId, id)), token), Times.Once());
        result.Should().BeOfType<ValidationProblem>();
    }
    
    [Test, RecursiveMoqAutoData]
    public async Task Then_Excluded_Field_Updates_Returns_BadRequest(
        EmployerProfileAddressEntity entity,
        long accountLegalEntityId,
        int id,
        Mock<IEmployerProfileAddressRepository> repository,
        [Greedy] EmployerProfileAddressController sut,
        CancellationToken token)
    {
        // arrange
        var patchRequest = new JsonPatchDocument<EmployerProfileAddress>();
        patchRequest.Operations.Add(new Operation<EmployerProfileAddress>("replace", $"/{nameof(EmployerProfileAddressEntity.AccountLegalEntityId)}", null, "A new value"));
        repository.Setup(x => x.GetOneAsync(It.IsAny<EmployerProfileAddressKey>(), It.IsAny<CancellationToken>())).ReturnsAsync(entity);

        // act
        var result = await sut.PatchOne(repository.Object, accountLegalEntityId, id, patchRequest, token);
        
        // assert
        repository.Verify(x => x.GetOneAsync(ItIs.EquivalentTo(new EmployerProfileAddressKey(accountLegalEntityId, id)), token), Times.Once());
        result.Should().BeOfType<ValidationProblem>();
    }
}