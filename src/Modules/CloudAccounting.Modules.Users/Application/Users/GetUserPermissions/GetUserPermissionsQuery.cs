using CloudAccounting.Common.Application.Authorization;
using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.Users.Application.Users.GetUserPermissions;

public sealed record GetUserPermissionsQuery(string IdentityId) : IQuery<PermissionsResponse>;
