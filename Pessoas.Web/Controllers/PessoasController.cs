using Microsoft.AspNetCore.Mvc;
using Pessoas.Application.DTOs;
using Pessoas.Application.Interfaces;

namespace Pessoas.Web.Controllers;

public class PessoasController : Controller
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService ?? throw new ArgumentNullException(nameof(pessoaService));
    }

    // GET: /Pessoas
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var pessoas = await _pessoaService.GetAllAsync(cancellationToken);
        return View(pessoas);
    }

    // GET: /Pessoas/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var pessoa = await _pessoaService.GetByIdAsync(id, cancellationToken);
        if (pessoa == null)
        {
            return NotFound();
        }
        return View(pessoa);
    }

    // GET: /Pessoas/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Pessoas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePessoaDto createDto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(createDto);
        }

        try
        {
            await _pessoaService.CreateAsync(createDto, cancellationToken);
            TempData["SuccessMessage"] = "Pessoa criada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(createDto);
        }
    }

    // GET: /Pessoas/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var pessoa = await _pessoaService.GetByIdAsync(id, cancellationToken);
        if (pessoa == null)
        {
            return NotFound();
        }

        var updateDto = new UpdatePessoaDto(pessoa.IdPessoa, pessoa.Nome);
        return View(updateDto);
    }

    // POST: /Pessoas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePessoaDto updateDto, CancellationToken cancellationToken)
    {
        if (id != updateDto.IdPessoa)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(updateDto);
        }

        try
        {
            await _pessoaService.UpdateAsync(updateDto, cancellationToken);
            TempData["SuccessMessage"] = "Pessoa atualizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(updateDto);
        }
    }

    // GET: /Pessoas/Delete/5
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var pessoa = await _pessoaService.GetByIdAsync(id, cancellationToken);
        if (pessoa == null)
        {
            return NotFound();
        }
        return View(pessoa);
    }

    // POST: /Pessoas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _pessoaService.DeleteAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Pessoa removida com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
