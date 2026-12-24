using Microsoft.EntityFrameworkCore;
using Pessoas.Domain.Entities;
using Pessoas.Domain.Interfaces;
using Pessoas.Infrastructure.Persistence;

namespace Pessoas.Infrastructure.Repositories;

public class PessoaRepository : IPessoaRepository
{
    private readonly AppDbContext _context;

    public PessoaRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<Pessoa>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Pessoas
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Pessoa?> GetByIdAsync(int idPessoa, CancellationToken cancellationToken = default)
    {
        return await _context.Pessoas
            .FirstOrDefaultAsync(p => p.IdPessoa == idPessoa, cancellationToken);
    }

    public async Task<Pessoa> AddAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pessoa);

        await _context.Pessoas.AddAsync(pessoa, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return pessoa;
    }

    public async Task UpdateAsync(Pessoa pessoa, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pessoa);

        _context.Pessoas.Update(pessoa);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int idPessoa, CancellationToken cancellationToken = default)
    {
        var pessoa = await GetByIdAsync(idPessoa, cancellationToken);
        if (pessoa != null)
        {
            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
