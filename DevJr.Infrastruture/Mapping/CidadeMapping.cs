using DevJr.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace DevJr.Infrastruture.Mapping
{
    public class CidadeMapping : EntityTypeConfiguration<Cidade>
    {
        public CidadeMapping()
        {
            ToTable("Cidade");
            HasKey(c => c.Id);
            Property(c => c.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.Nome).HasColumnName("Nome").HasMaxLength(50);
            Property(c => c.IdEstado).HasColumnName("IdEstado").IsRequired();
            HasRequired(c => c.Estado).WithMany(c => c.Cidade).HasForeignKey(c => c.IdEstado);
        }
    }
}
