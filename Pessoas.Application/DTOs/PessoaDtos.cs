namespace Pessoas.Application.DTOs;

public record PessoaDto(int IdPessoa, string Nome);

public record CreatePessoaDto(string Nome);

public record UpdatePessoaDto(int IdPessoa, string Nome);
