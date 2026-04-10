using DevJr.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace DevJr.Infrastruture.Mapping
{
    public class EstadoMapping : EntityTypeConfiguration<Estado>
    {
        public EstadoMapping()
        {
            ToTable("Estado");
            HasKey(c => c.Id);
            Property(c => c.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.Nome).HasColumnName("Nome").HasMaxLength(50);
            Property(c => c.UF).HasColumnName("UF").HasColumnType("Char").HasMaxLength(2);
        }
    }
}
