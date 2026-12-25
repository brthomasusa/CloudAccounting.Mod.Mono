using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.Users.Application.Users.RegisterUser;

public sealed record RegisterUserCommand(string Email, string Password, string FirstName, string LastName, Guid CompanyId)
    : ICommand<Guid>;
