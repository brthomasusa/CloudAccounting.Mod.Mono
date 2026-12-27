using CloudAccounting.Common.Application.Messaging;

namespace CloudAccounting.Modules.GL.Application.Companies.GetCompany;

public sealed record GetCompanyByNameQuery(string CompanyName) : IQuery<CompanyResponse>;
