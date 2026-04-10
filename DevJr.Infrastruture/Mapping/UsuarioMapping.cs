using DevJr.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace DevJr.Infrastruture.Mapping
{
    public class UsuarioMapping : EntityTypeConfiguration<Usuario>
    {
        public UsuarioMapping()
        {
            ToTable("Usuario");
            HasKey(c => c.Id);
            Property(c => c.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.NomeUsuario).HasColumnName("NomeUsuario").HasMaxLength(30).IsRequired();
            Property(c => c.SenhaUsuario).HasColumnName("SenhaUsuario").HasMaxLength(100).IsRequired();
        }
    }
}
