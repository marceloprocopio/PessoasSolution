namespace Pessoas.Domain.Entities;

public class Pessoa
{
    public int IdPessoa { get; private set; }
    public string Nome { get; private set; } = string.Empty;

    // Construtor privado para EF Core / deserialização
    private Pessoa() { }

    public Pessoa(string nome)
    {
        SetNome(nome);
    }

    public Pessoa(int idPessoa, string nome)
    {
        if (idPessoa <= 0)
            throw new ArgumentException("O ID da pessoa deve ser maior que zero.", nameof(idPessoa));

        IdPessoa = idPessoa;
        SetNome(nome);
    }

    public void Update(string nome)
    {
        SetNome(nome);
    }

    private void SetNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da pessoa é obrigatório.", nameof(nome));

        if (nome.Trim().Length < 2 || nome.Trim().Length > 100)
            throw new ArgumentException("O nome da pessoa deve possuir entre 2 e 100 caracteres.", nameof(nome));

        Nome = nome.Trim();
    }
}
