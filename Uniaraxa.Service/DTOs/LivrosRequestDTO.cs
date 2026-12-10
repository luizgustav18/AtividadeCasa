
namespace Uniaraxa.Service.DTOs
{
    public record LivrosRequestDTO (
        string Titulo,
        string Autor,
        int AnoPublicacao,
        bool Disponivel
    );
}
