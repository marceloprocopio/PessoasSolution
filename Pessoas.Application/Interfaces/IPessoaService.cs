using Pessoas.Application.DTOs;

namespace Pessoas.Application.Interfaces;

public interface IPessoaService
{
    Task<IEnumerable<PessoaDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PessoaDto?> GetByIdAsync(int idPessoa, CancellationToken cancellationToken = default);
    Task<PessoaDto> CreateAsync(CreatePessoaDto createDto, CancellationToken cancellationToken = default);
    Task UpdateAsync(UpdatePessoaDto updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int idPessoa, CancellationToken cancellationToken = default);
}
