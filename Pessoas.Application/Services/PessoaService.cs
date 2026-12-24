using Pessoas.Application.DTOs;
using Pessoas.Application.Interfaces;
using Pessoas.Domain.Entities;
using Pessoas.Domain.Interfaces;

namespace Pessoas.Application.Services;

public class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _repository;

    public PessoaService(IPessoaRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IEnumerable<PessoaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var pessoas = await _repository.GetAllAsync(cancellationToken);
        return pessoas.Select(p => new PessoaDto(p.IdPessoa, p.Nome));
    }

    public async Task<PessoaDto?> GetByIdAsync(int idPessoa, CancellationToken cancellationToken = default)
    {
        var pessoa = await _repository.GetByIdAsync(idPessoa, cancellationToken);
        if (pessoa == null) return null;

        return new PessoaDto(pessoa.IdPessoa, pessoa.Nome);
    }

    public async Task<PessoaDto> CreateAsync(CreatePessoaDto createDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createDto);

        var pessoa = new Pessoa(createDto.Nome);
        var created = await _repository.AddAsync(pessoa, cancellationToken);

        return new PessoaDto(created.IdPessoa, created.Nome);
    }

    public async Task UpdateAsync(UpdatePessoaDto updateDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updateDto);

        var existingPessoa = await _repository.GetByIdAsync(updateDto.IdPessoa, cancellationToken)
            ?? throw new KeyNotFoundException($"Pessoa com ID {updateDto.IdPessoa} não foi encontrada.");

        existingPessoa.Update(updateDto.Nome);
        await _repository.UpdateAsync(existingPessoa, cancellationToken);
    }

    public async Task DeleteAsync(int idPessoa, CancellationToken cancellationToken = default)
    {
        var existingPessoa = await _repository.GetByIdAsync(idPessoa, cancellationToken)
            ?? throw new KeyNotFoundException($"Pessoa com ID {idPessoa} não foi encontrada.");

        await _repository.DeleteAsync(existingPessoa.IdPessoa, cancellationToken);
    }
}
