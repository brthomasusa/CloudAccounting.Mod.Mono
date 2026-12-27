using System.Data.Common;
using Dapper;
using CloudAccounting.Common.Application.Data;
using CloudAccounting.Common.Application.Messaging;
using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Application.Tenants.GetTenants;

internal sealed class GetTenantsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetTenantsQuery, TenantListResponse>
{
    public async Task<Result<TenantListResponse>> Handle(GetTenantsQuery request, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 id AS {nameof(TenantDto.Id)},
                 name AS {nameof(TenantDto.Name)},
                 contact_first_name AS {nameof(TenantDto.ContactFirstName)},
                 contact_middle_name AS {nameof(TenantDto.ContactMiddleName)},
                 contact_last_name AS {nameof(TenantDto.ContactLastName)},
                 contact_telephone AS {nameof(TenantDto.ContactTelephone)},  
                 contact_fax AS {nameof(TenantDto.ContactFax)},
                 contact_email AS {nameof(TenantDto.ContactEmail)},
                 address_line1 AS {nameof(TenantDto.AddressLine1)},
                 address_line2 AS {nameof(TenantDto.AddressLine2)},
                 city AS {nameof(TenantDto.City)},
                 state_code AS {nameof(TenantDto.StateCode)},
                 zipcode AS {nameof(TenantDto.Zipcode)}                 
             FROM gl.tenants
             """;

        IEnumerable<TenantDto> tenants = await connection.QueryAsync<TenantDto>(sql);

        return Result.Success(new TenantListResponse
        {
            Tenants = [.. tenants]
        });
    }
}
