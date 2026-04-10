using System.Collections.Generic;

namespace DevJr.Entity
{
    public class Cidade
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int IdEstado { get; set; }
        public Estado Estado { get; set; }
        public ICollection<Cliente> Cliente { get; set; }
        public Cidade()
        {
            Cliente = new HashSet<Cliente>();
        }
    }
}
