using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.GL.Application.Companies.GetCompany;

public sealed record GetCompanyByIdQuery(int CompanyId) : IQuery<CompanyResponse>;
