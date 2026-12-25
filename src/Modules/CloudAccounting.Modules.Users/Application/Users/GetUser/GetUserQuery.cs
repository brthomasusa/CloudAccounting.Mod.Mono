using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.Users.Application.Users.GetUser;

public sealed record GetUserQuery(Guid UserId) : IQuery<UserResponse>;
