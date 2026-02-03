using Ardalis.CleanArchitecture.Core.ContributorAggregate;

namespace Ardalis.CleanArchitecture.UseCases.Contributors.Get;

public record GetContributorQuery(ContributorId ContributorId) : IQuery<Result<ContributorDto>>;
