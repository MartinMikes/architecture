using Ardalis.CleanArchitecture.Core.ContributorAggregate;
using Vogen;

namespace Ardalis.CleanArchitecture.Infrastructure.Data.Config;

[EfCoreConverter<ContributorId>]
[EfCoreConverter<ContributorName>]
internal partial class VogenEfCoreConverters;
