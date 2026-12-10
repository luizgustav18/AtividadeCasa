using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Service.Services;
using Uniaraxa.Service.DTOs;
using Uniaraxa.Service.Exceptions;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]

public class LivrosControllers(LivrosService service) : ControllerBase
{

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LivroResponseDTO>), StatusCodes.Status200OK)]

    public ActionResult<IReadOnlyList<LivroResponseDTO>> Listar() => Ok(service.Listar());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<LivroResponseDTO> ObterPorId(int id)
    {
        try { return Ok(service.ObterPorId(id)); }
        catch (NotFoundExeptions ex) { return NotFound(ex.Message); }
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivroResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    public ActionResult<LivroResponseDTO> Criar([FromBody] LivrosRequestDTO livroRequest)
    {
        try
        {
            var livroCriado = service.Criar(livroRequest);
            return CreatedAtAction(nameof(ObterPorId), new { id = livroCriado.Id }, livroCriado);
        }
        catch (ConflitException ex) { return Conflict(ex.Message); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]

    public IActionResult Atualizar(int id, [FromBody] LivrosRequestDTO livroRequest)
    {
        try
        {
            service.Atualizar(id, livroRequest);
            return NoContent();
        }
        catch (NotFoundExeptions ex) { return NotFound(ex.Message); }
        catch (ConflitException ex) { return Conflict(ex.Message); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        try
        {
            service.Deletar(id);
            return NoContent();
        }
        catch (NotFoundExeptions ex) { return NotFound(ex.Message); }
        catch (ConflitException ex) { return Conflict(ex.Message); }
    }
}
