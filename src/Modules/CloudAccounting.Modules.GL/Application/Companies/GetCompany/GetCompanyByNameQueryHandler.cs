using System.Data.Common;
using Dapper;
using CloudAccounting.Common.Application.Data;
using CloudAccounting.Common.Application.Messaging;
using CloudAccounting.Common.Domain;

namespace CloudAccounting.Modules.GL.Application.Companies.GetCompany;

internal sealed class GetCompanyByNameQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetCompanyByNameQuery, CompanyResponse>
{
    public async Task<Result<CompanyResponse>> Handle(GetCompanyByNameQuery request, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 company_id AS {nameof(CompanyResponse.CompanyId)},
                 tenant_id AS {nameof(CompanyResponse.TenantId)},
                 company_name AS {nameof(CompanyResponse.CompanyName)},
                 address_line_1 AS {nameof(CompanyResponse.AddressLine1)},
                 address_line_2 AS {nameof(CompanyResponse.AddressLine2)},
                 city AS {nameof(CompanyResponse.City)},
                 state_code AS {nameof(CompanyResponse.StateCode)},
                 zipcode AS {nameof(CompanyResponse.Zipcode)},
                 phone AS {nameof(CompanyResponse.Phone)},
                 fax AS {nameof(CompanyResponse.Fax)},
                 domain_name AS {nameof(CompanyResponse.DomainName)}
             FROM gl.company
             WHERE company_name = @CompanyName
            """;

        CompanyResponse company = await connection.QuerySingleAsync<CompanyResponse>(sql, new { request.CompanyName });

        return Result.Success(company);
    }
}
