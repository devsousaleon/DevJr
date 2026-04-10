using System.Collections.Generic;

namespace DevJr.Entity
{
    public class Estado
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string UF { get; set; }
        public virtual ICollection<Cidade> Cidade { get; set; }
        public Estado()
        {
            Cidade = new HashSet<Cidade>();
        }
    }
}
