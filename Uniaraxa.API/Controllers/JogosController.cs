using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController : ControllerBase
{
    private readonly IJogoService _service;

    public JogosController(IJogoService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<Jogo>> ObterTodos() => Ok(_service.ObterTodos());

    [HttpGet("{id:int}")]
    public ActionResult<Jogo> ObterPorId(int id)
    {
        var jogo = _service.ObterPorId(id);
        return jogo is null ? NotFound(new { mensagem = "Jogo não encontrado." }) : Ok(jogo);
    }

    [HttpGet("genero/{genero}")]
    public ActionResult<List<Jogo>> ObterPorGenero(string genero) => Ok(_service.ObterPorGenero(genero));

    [HttpGet("ativos")]
    public ActionResult<List<Jogo>> ObterAtivos() => Ok(_service.ObterAtivos());

    [HttpGet("preco")]
    public ActionResult<List<Jogo>> ObterPorFaixaDePreco([FromQuery] decimal minimo = 0, [FromQuery] decimal maximo = decimal.MaxValue)
    {
        try
        {
            return Ok(_service.ObterPorFaixaDePreco(minimo, maximo));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult<Jogo> Adicionar([FromBody] Jogo jogo)
    {
        try
        {
            var criado = _service.Adicionar(jogo);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] Jogo jogo)
    {
        try
        {
            return _service.Atualizar(id, jogo) ? NoContent() : NotFound(new { mensagem = "Jogo não encontrado." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id)
    {
        return _service.Excluir(id) ? NoContent() : NotFound(new { mensagem = "Jogo não encontrado." });
    }
}
