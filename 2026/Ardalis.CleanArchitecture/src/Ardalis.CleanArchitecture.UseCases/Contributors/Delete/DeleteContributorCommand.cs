using Ardalis.CleanArchitecture.Core.ContributorAggregate;

namespace Ardalis.CleanArchitecture.UseCases.Contributors.Delete;

public record DeleteContributorCommand(ContributorId ContributorId) : ICommand<Result>;
