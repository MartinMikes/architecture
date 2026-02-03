using Ardalis.CleanArchitecture.Core.ContributorAggregate;

namespace Ardalis.CleanArchitecture.UseCases.Contributors.Update;

public record UpdateContributorCommand(ContributorId ContributorId, ContributorName NewName) : ICommand<Result<ContributorDto>>;
