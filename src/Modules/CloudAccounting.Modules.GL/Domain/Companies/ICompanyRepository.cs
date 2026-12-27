namespace CloudAccounting.Modules.GL.Domain.Companies;

public interface ICompanyRepository
{
    Task<Company?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(Company company);
}
