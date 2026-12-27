using FluentValidation;

namespace CloudAccounting.Modules.GL.Application.Tenants.CreateTenant;

public sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.ContactFirstName).NotEmpty();
        RuleFor(x => x.ContactLastName).NotEmpty();
        RuleFor(x => x.ContactTelephone).NotEmpty();
        RuleFor(x => x.ContactPassword).NotEmpty();
        RuleFor(x => x.AddressLine1).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.StateCode).NotEmpty();
        RuleFor(x => x.Zipcode).NotEmpty();
    }
}
