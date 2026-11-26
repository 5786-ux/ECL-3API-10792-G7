using GestaoRequisicoes.Data;
using GestaoRequisicoes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoRequisicoes.Controllers;

public class RequisitantesController : Controller
{
    private readonly AppDbContext _context;

    public RequisitantesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var requisitantes = await _context.Requisitantes.OrderBy(r => r.Nome).ToListAsync();
        return View(requisitantes);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Email,Departamento")] Requisitante requisitante)
    {
        if (await _context.Requisitantes.AnyAsync(r => r.Email == requisitante.Email))
        {
            ModelState.AddModelError("Email", "Já existe um requisitante com este email.");
        }

        if (!ModelState.IsValid)
        {
            return View(requisitante);
        }

        _context.Add(requisitante);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Requisitante registado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var requisitante = await _context.Requisitantes.FindAsync(id);
        if (requisitante == null) return NotFound();

        return View(requisitante);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Departamento")] Requisitante requisitante)
    {
        if (id != requisitante.Id) return NotFound();

        if (await _context.Requisitantes.AnyAsync(r => r.Email == requisitante.Email && r.Id != requisitante.Id))
        {
            ModelState.AddModelError("Email", "Já existe outro requisitante com este email.");
        }

        if (!ModelState.IsValid)
        {
            return View(requisitante);
        }

        if (!await _context.Requisitantes.AnyAsync(r => r.Id == id)) return NotFound();

        _context.Update(requisitante);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Requisitante atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var requisitante = await _context.Requisitantes.FindAsync(id);
        if (requisitante == null) return NotFound();

        return View(requisitante);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var requisitante = await _context.Requisitantes.FindAsync(id);
        if (requisitante == null) return NotFound();

        if (await _context.Requisicoes.AnyAsync(r => r.RequisitanteId == id))
        {
            TempData["Erro"] = "Não é possível apagar: este requisitante já tem requisições associadas.";
            return RedirectToAction(nameof(Index));
        }

        _context.Requisitantes.Remove(requisitante);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Requisitante apagado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}