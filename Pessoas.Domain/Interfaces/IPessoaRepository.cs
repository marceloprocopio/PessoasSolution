using Pessoas.Domain.Entities;

namespace Pessoas.Domain.Interfaces;

public interface IPessoaRepository
{
    Task<IEnumerable<Pessoa>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Pessoa?> GetByIdAsync(int idPessoa, CancellationToken cancellationToken = default);
    Task<Pessoa> AddAsync(Pessoa pessoa, CancellationToken cancellationToken = default);
    Task UpdateAsync(Pessoa pessoa, CancellationToken cancellationToken = default);
    Task DeleteAsync(int idPessoa, CancellationToken cancellationToken = default);
}
