using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.Users.Application.Users.UpdateUser;

public sealed record UpdateUserCommand(Guid UserId, string FirstName, string LastName) : ICommand;
