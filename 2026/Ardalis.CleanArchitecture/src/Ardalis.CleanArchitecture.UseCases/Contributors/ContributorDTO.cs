using Ardalis.CleanArchitecture.Core.ContributorAggregate;

namespace Ardalis.CleanArchitecture.UseCases.Contributors;
public record ContributorDto(ContributorId Id, ContributorName Name, PhoneNumber PhoneNumber);
