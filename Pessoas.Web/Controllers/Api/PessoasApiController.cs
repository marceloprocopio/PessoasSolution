using Microsoft.AspNetCore.Mvc;
using Pessoas.Application.DTOs;
using Pessoas.Application.Interfaces;

namespace Pessoas.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class PessoasApiController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasApiController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService ?? throw new ArgumentNullException(nameof(pessoaService));
    }

    /// <summary>
    /// Retorna todas as pessoas cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PessoaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PessoaDto>>> GetAll(CancellationToken cancellationToken)
    {
        var pessoas = await _pessoaService.GetAllAsync(cancellationToken);
        return Ok(pessoas);
    }

    /// <summary>
    /// Obtém uma pessoa específica pelo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PessoaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PessoaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var pessoa = await _pessoaService.GetByIdAsync(id, cancellationToken);
        if (pessoa == null)
        {
            return NotFound(new { Message = $"Pessoa com ID {id} não foi encontrada." });
        }
        return Ok(pessoa);
    }

    /// <summary>
    /// Cadastra uma nova pessoa.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PessoaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PessoaDto>> Create([FromBody] CreatePessoaDto createDto, CancellationToken cancellationToken)
    {
        try
        {
            var createdPessoa = await _pessoaService.CreateAsync(createDto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = createdPessoa.IdPessoa }, createdPessoa);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Atualiza os dados de uma pessoa existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePessoaDto updateDto, CancellationToken cancellationToken)
    {
        if (id != updateDto.IdPessoa)
        {
            return BadRequest(new { Message = "O ID informado na rota é divergente do ID no corpo da requisição." });
        }

        try
        {
            await _pessoaService.UpdateAsync(updateDto, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Remove uma pessoa do sistema.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _pessoaService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
    }
}
