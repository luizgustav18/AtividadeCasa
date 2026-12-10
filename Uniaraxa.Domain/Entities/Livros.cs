using System;
using System.ComponentModel.DataAnnotations;


namespace Uniaraxa.Domain.Entities
{
    public class Livros
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Autor { get; set; } = string.Empty;
        [Required]
        public int AnoPublicacao { get; set; }

        public bool Disponivel { get; set; } = true;

        public static void Validar(string titulo, string autor, int anoPublicacao)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título não pode ser vazio.", nameof(titulo));
            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("O autor não pode ser vazio.", nameof(autor));
            if (anoPublicacao <= 0)
                throw new ArgumentException("O ano de publicação deve ser maior que zero.", nameof(anoPublicacao));
        }
        private Livros(string titulo, string autor, int anoPublicacao,bool disponivel)
        {
            Validar(titulo, autor, anoPublicacao);
            Titulo = titulo.Trim();
            Autor = autor.Trim();
            AnoPublicacao = anoPublicacao;
            Disponivel = disponivel;
        }

        public static Livros Criar(string titulo, string autor, int anoPublicacao, bool disponivel)
            => new (titulo, autor, anoPublicacao, disponivel);
        
        public void DefinirId(int id )
        {
            if (id != 0 && id <= 0)
                throw new ArgumentException("O Id deve ser maior que zero.", nameof(id));
            if (id <= 0)
                throw new ArgumentException("O Id deve ser maior que zero.", nameof(id));
            Id = id;
        }

        public void Atualizar(string titulo, string autor, int anoPublicacao, bool disponivel)
        {
            Validar(titulo, autor, anoPublicacao);
            Titulo = titulo.Trim();
            Autor = autor.Trim();
            AnoPublicacao = anoPublicacao;
            Disponivel = disponivel;
        }
    }
}
