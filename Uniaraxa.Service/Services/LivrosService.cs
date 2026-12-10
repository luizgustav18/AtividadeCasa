using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.DTOs;
using Uniaraxa.Service.Exceptions;

namespace Uniaraxa.Service.Services
{
    public class LivrosService (ILivrosRepository repository)
    {
        public IReadOnlyCollection<LivroResponseDTO> Listar() => repository.Listar().Select(Mapear).ToList();

        private LivroResponseDTO Mapear(Livros livro) => new(livro.Id, livro.Titulo, livro.Autor, livro.AnoPublicacao, livro.Disponivel);

        private void ValidarDuplicidade(string titulo, string autor, int? ignorarId = null)
        {
            if (repository.ExisteTituloAutor(titulo, autor, ignorarId))
                throw new ConflitException($"Já existe um livro com o título '{titulo}' e autor '{autor}'.");
        }

        public LivroResponseDTO ObterPorId(int id)
        {
            var livro = repository.ObterPorId(id);
            if (livro is null)
                throw new NotFoundExeptions($"Livro com id {id} não encontrado.");
            return Mapear(livro);
        }

        public LivroResponseDTO Criar(LivrosRequestDTO livroRequest)
        {
            ValidarDuplicidade(livroRequest.Titulo, livroRequest.Autor);
            var livro = Livros.Criar(livroRequest.Titulo, livroRequest.Autor, livroRequest.AnoPublicacao, livroRequest.Disponivel);
            repository.AddLivro(livro);
            return Mapear(livro);
        }

        public void Atualizar(int id, LivrosRequestDTO livroRequest)
        {
            var livroExistente = repository.ObterPorId(id) 
           ?? throw new NotFoundExeptions($"Livro com id {id} não encontrado.");

            ValidarDuplicidade(livroRequest.Titulo, livroRequest.Autor, id);
            livroExistente.Atualizar(livroRequest.Titulo, livroRequest.Autor, livroRequest.AnoPublicacao, livroRequest.Disponivel);
            repository.UpdateLivro(livroExistente);
        }

        public void Deletar(int id)
        {
            var livroExistente = repository.ObterPorId(id)
           ?? throw new NotFoundExeptions($"Livro com id {id} não encontrado.");
            repository.DeleteLivro(id);
        }
    }
}
