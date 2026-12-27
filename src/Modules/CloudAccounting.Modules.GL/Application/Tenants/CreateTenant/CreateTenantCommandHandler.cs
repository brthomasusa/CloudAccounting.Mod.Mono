using CloudAccounting.Common.Application.Messaging;
using CloudAccounting.Common.Domain;
using CloudAccounting.Modules.GL.Application.Data;
using CloudAccounting.Modules.GL.Domain.Tenants;

namespace CloudAccounting.Modules.GL.Application.Tenants.CreateTenant;

public sealed class CreateTenantCommandHandler
(
    ITenantRepository tenantRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<CreateTenantCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateTenantCommand command, CancellationToken cancellationToken)
    {
        Result<Tenant> result = Tenant.Create(
            command.Name,
            command.ContactFirstName,
            command.ContactMiddleName,
            command.ContactLastName,
            command.ContactTelephone,
            command.ContactFax,
            command.ContactEmail,
            command.ContactPassword,
            command.AddressLine1,
            command.AddressLine2,
            command.City,
            command.StateCode,
            command.Zipcode);

        if (result.IsFailure)
        {
            return Result.Failure<Guid>(result.Error);
        }

        tenantRepository.Insert(result.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(result.Value.Id);
    }
}
