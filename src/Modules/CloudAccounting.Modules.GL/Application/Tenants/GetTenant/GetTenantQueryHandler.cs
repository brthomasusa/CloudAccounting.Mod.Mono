using System.Data.Common;
using Dapper;
using CloudAccounting.Common.Application.Data;
using CloudAccounting.Common.Application.Messaging;
using CloudAccounting.Common.Domain;
using CloudAccounting.Modules.GL.Domain.Tenants;

namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenant;

internal sealed class GetTenantQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetTenantQuery, TenantResponse>
{
    public async Task<Result<TenantResponse>> Handle(GetTenantQuery request, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 id AS {nameof(TenantResponse.Id)},
                 name AS {nameof(TenantResponse.Name)},
                 contact_first_name AS {nameof(TenantResponse.ContactFirstName)},
                 contact_middle_name AS {nameof(TenantResponse.ContactMiddleName)},
                 contact_last_name AS {nameof(TenantResponse.ContactLastName)},
                 contact_telephone AS {nameof(TenantResponse.ContactTelephone)},  
                 contact_fax AS {nameof(TenantResponse.ContactFax)},
                 contact_email AS {nameof(TenantResponse.ContactEmail)},
                 address_line1 AS {nameof(TenantResponse.AddressLine1)},
                 address_line2 AS {nameof(TenantResponse.AddressLine2)},
                 city AS {nameof(TenantResponse.City)},
                 state_code AS {nameof(TenantResponse.StateCode)},
                 zipcode AS {nameof(TenantResponse.Zipcode)}                 
             FROM gl.tenants
             WHERE id = @TenantId
             """;

        TenantResponse? tenant = await connection.QuerySingleOrDefaultAsync<TenantResponse>(sql, request);

        if (tenant is null)
        {
            return Result.Failure<TenantResponse>(TenantErrors.NotFound(request.TenantId));
        }

        return tenant;
    }
}
