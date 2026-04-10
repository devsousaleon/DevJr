using DevJr.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace DevJr.Infrastruture.Mapping
{
    public class ClienteMapping : EntityTypeConfiguration<Cliente>
    {
        public ClienteMapping()
        {
            ToTable("Cliente");
            HasKey(c => c.Id);
            Property(c => c.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.Nome).HasColumnName("Nome").HasMaxLength(80).IsRequired();
            Property(c => c.CEP).HasColumnName("CEP").HasMaxLength(8);
            Property(c => c.CPFCNPJ).HasColumnName("CPFCNPJ").HasMaxLength(14).IsRequired();
            Property(c => c.Endereco).HasColumnName("Endereco").HasMaxLength(100);
            Property(c => c.Numero).HasColumnName("Numero").HasMaxLength(20);
            Property(c => c.Complemento).HasColumnName("Complemento").HasMaxLength(60);
            Property(c => c.Bairro).HasColumnName("Bairro").HasMaxLength(100);
            Property(c => c.DataNascimento).HasColumnName("DataNascimento").IsRequired().HasColumnType("Date");
            Property(c => c.IdCidade).HasColumnName("IdCidade");
            HasRequired(c => c.Cidade).WithMany(c => c.Cliente).HasForeignKey(c => c.IdCidade);
        }
    }
}
