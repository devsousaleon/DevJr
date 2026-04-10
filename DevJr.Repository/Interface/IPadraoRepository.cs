using System.Linq;

namespace DevJr.Repository.Interface
{
    public interface IPadraoRepository<T> where T : class
    {
        string Incluir(T entity);
        string Alterar(T entity);
        string Excluir(T entity);
        T Selecionar(int Id);
        IQueryable<T> SelecionarTodos();
        IQueryable<T> Filtrar(string conditiion);
    }
}
