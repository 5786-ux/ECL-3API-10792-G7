using GestaoRequisicoes.Data;
using GestaoRequisicoes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoRequisicoes.ViewModels;

namespace GestaoRequisicoes.Controllers;

public class RecursosController : Controller
{
    private readonly AppDbContext _context;

    public RecursosController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var recursos = await _context.Recursos.OrderBy(r => r.Codigo).ToListAsync();
        return View(recursos);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Codigo,Designacao,Tipo,Disponivel")] Recurso recurso)
    {
        if (await _context.Recursos.AnyAsync(r => r.Codigo == recurso.Codigo))
        {
            ModelState.AddModelError("Codigo", "Já existe um recurso com este código.");
        }

        if (!ModelState.IsValid)
        {
            return View(recurso);
        }

        _context.Add(recurso);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Recurso registado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var recurso = await _context.Recursos.FindAsync(id);
        if (recurso == null) return NotFound();

        return View(recurso);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Codigo,Designacao,Tipo,Disponivel")] Recurso recurso)
    {
        if (id != recurso.Id) return NotFound();

        if (await _context.Recursos.AnyAsync(r => r.Codigo == recurso.Codigo && r.Id != recurso.Id))
        {
            ModelState.AddModelError("Codigo", "Já existe outro recurso com este código.");
        }

        if (!ModelState.IsValid)
        {
            return View(recurso);
        }

        if (!await _context.Recursos.AnyAsync(r => r.Id == id)) return NotFound();

        _context.Update(recurso);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Recurso atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var recurso = await _context.Recursos.FindAsync(id);
        if (recurso == null) return NotFound();

        return View(recurso);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var recurso = await _context.Recursos.FindAsync(id);
        if (recurso == null) return NotFound();

        if (await _context.Requisicoes.AnyAsync(r => r.RecursoId == id))
        {
            TempData["Erro"] = "Não é possível apagar: este recurso já tem requisições associadas.";
            return RedirectToAction(nameof(Index));
        }

        _context.Recursos.Remove(recurso);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Recurso apagado com sucesso.";
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Disponibilidade(DateTime? data)
    {
        var dia = (data ?? DateTime.Today).Date;

        var ativas = await _context.Requisicoes
            .Include(r => r.Requisitante)
            .Where(r => r.Estado == EstadoRequisicao.Ativa
                        && r.DataInicio <= dia
                        && r.DataFim >= dia)
            .ToListAsync();

        var recursos = await _context.Recursos.OrderBy(r => r.Codigo).ToListAsync();

        var itens = recursos.Select(r =>
        {
            var requisicao = ativas.FirstOrDefault(a => a.RecursoId == r.Id);
            return new RecursoEstadoItem
            {
                Id = r.Id,
                Codigo = r.Codigo,
                Designacao = r.Designacao,
                Tipo = r.Tipo,
                Disponivel = r.Disponivel,
                Requisitado = requisicao != null,
                Requisitante = requisicao?.Requisitante?.Nome,
                DataFim = requisicao?.DataFim
            };
        }).ToList();

        return View(new DisponibilidadeViewModel { Data = dia, Recursos = itens });
    }
}