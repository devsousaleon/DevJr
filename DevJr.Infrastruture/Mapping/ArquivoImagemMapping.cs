using DevJr.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace DevJr.Infrastruture.Mapping
{
    public class ArquivoImagemMapping : EntityTypeConfiguration<ArquivoImagem>
    {
        public ArquivoImagemMapping()
        {
            ToTable("ArquivoImagem");
            HasKey(c => c.Id);
            Property(c => c.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.NomeArquivo).HasColumnName("NomeArquivo").HasMaxLength(100);
            Property(c => c.ConteudoImagem).HasColumnName("ConteudoImagem");
            Property(c => c.ClienteId).HasColumnName("ClienteId").IsRequired();
            HasRequired(c => c.Cliente).WithMany(c => c.ArquivoImagem).HasForeignKey(c => c.ClienteId);
        }
    }
}
