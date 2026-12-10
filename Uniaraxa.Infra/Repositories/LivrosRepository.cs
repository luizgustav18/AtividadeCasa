
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories;

public class LivrosRepository : ILivrosRepository
{
    private readonly List<Livros> _livros = [];
    private int _proximoid = 1;

    public IReadOnlyCollection<Livros> Listar()
        => _livros.ToList();

    public Livros? ObterPorId(int id)
        => _livros.FirstOrDefault(l => l.Id == id);

    public bool ExisteTituloAutor(string titulo, string autor, int? ignorarId = null)
    {
        return _livros.Any(l =>
            l.Titulo.Trim().Equals(titulo.Trim(), StringComparison.OrdinalIgnoreCase) &&
            l.Autor.Trim().Equals(autor.Trim(), StringComparison.OrdinalIgnoreCase) &&
            (!ignorarId.HasValue || l.Id != ignorarId.Value));
    }

    public void AddLivro(Livros livro)
    {
        livro.DefinirId(_proximoid++);
        _livros.Add(livro);
    }

    public void UpdateLivro(Livros livro)
    {
        var existente = ObterPorId(livro.Id);

        if (existente == null)
            return;

    }

    public void DeleteLivro(int id)
    {
        var livro = ObterPorId(id);

        if (livro != null)
            _livros.Remove(livro);
    }
}
