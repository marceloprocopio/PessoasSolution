using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pessoas.Domain.Entities;

namespace Pessoas.Infrastructure.Persistence.Configurations;

public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.ToTable("pessoa");

        builder.HasKey(p => p.IdPessoa);

        builder.Property(p => p.IdPessoa)
            .HasColumnName("idpessoa")
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Nome)
            .HasColumnName("nome")
            .HasMaxLength(100)
            .IsRequired();
    }
}
