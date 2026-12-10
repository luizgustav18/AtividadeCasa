
namespace Uniaraxa.Service.DTOs
{
    public record LivroResponseDTO (
        int Id,
        string Titulo,
        string Autor,
        int AnoPublicacao,
        bool Disponivel
    );
}
