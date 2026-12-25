using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.Users.Domain.Users;

public sealed class User : Entity
{
    private readonly List<Role> _roles = [];

    private User()
    {
    }

    public Guid Id { get; private set; }

    public string? Email { get; private set; }

    public string? FirstName { get; private set; }

    public string? LastName { get; private set; }

    public string? IdentityId { get; private set; }

    public Guid CompanyId { get; private set; }

    public IReadOnlyCollection<Role> Roles => [.. _roles];

    public static User Create(string email, string firstName, string lastName, string identityId, Guid companyId)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            IdentityId = identityId,
            CompanyId = companyId,
        };

        if (email == "admin@cloudcomputing.com")
        {
            user._roles.Add(Role.SystemAdmin);
            user._roles.Add(Role.TenantAdmin);
        }
        else
        {
            user._roles.Add(Role.AccountingClerk);
        }

        user.Raise(new UserRegisteredDomainEvent(user.Id));

        return user;
    }

    public void Update(string firstName, string lastName)
    {
        if (FirstName == firstName && LastName == lastName)
        {
            return;
        }

        FirstName = firstName;
        LastName = lastName;

        Raise(new UserProfileUpdatedDomainEvent(Id, FirstName, LastName));
    }
}
