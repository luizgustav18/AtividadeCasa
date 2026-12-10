
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface ILivrosRepository
    {
        IReadOnlyCollection<Livros> Listar();
        Livros? ObterPorId(int id);
        bool ExisteTituloAutor(string titulo, string autor,int? ignorarId=null);
        void AddLivro(Livros livro);
        void UpdateLivro(Livros livro);
        void DeleteLivro(int id);
    }
}
