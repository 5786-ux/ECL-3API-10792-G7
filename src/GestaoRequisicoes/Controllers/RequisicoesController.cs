using GestaoRequisicoes.Data;
using GestaoRequisicoes.Models;
using GestaoRequisicoes.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestaoRequisicoes.Controllers;

public class RequisicoesController : Controller
{
    private readonly AppDbContext _context;

    public RequisicoesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? recursoId, int? requisitanteId, EstadoRequisicao? estado)
    {
        var query = _context.Requisicoes
            .Include(r => r.Recurso)
            .Include(r => r.Requisitante)
            .AsQueryable();

        if (recursoId.HasValue)
        {
            query = query.Where(r => r.RecursoId == recursoId.Value);
        }

        if (requisitanteId.HasValue)
        {
            query = query.Where(r => r.RequisitanteId == requisitanteId.Value);
        }

        if (estado.HasValue)
        {
            query = query.Where(r => r.Estado == estado.Value);
        }

        var vm = new RequisicaoIndexViewModel
        {
            RecursoId = recursoId,
            RequisitanteId = requisitanteId,
            Estado = estado,
            Requisicoes = await query.OrderByDescending(r => r.DataInicio).ToListAsync(),
            Recursos = await _context.Recursos
                .OrderBy(r => r.Codigo)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Codigo + " - " + r.Designacao
                })
                .ToListAsync(),
            Requisitantes = await _context.Requisitantes
                .OrderBy(r => r.Nome)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Nome
                })
                .ToListAsync(),
            Estados = Enum.GetValues<EstadoRequisicao>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                })
                .ToList()
        };

        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new RequisicaoCreateViewModel();
        await PreencherListas(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RequisicaoCreateViewModel vm)
    {
        if (vm.DataInicio.HasValue && vm.DataFim.HasValue && vm.DataFim < vm.DataInicio)
        {
            ModelState.AddModelError("DataFim", "A data de fim não pode ser anterior à data de início.");
        }

        if (ModelState.IsValid)
        {
            var recurso = await _context.Recursos.FindAsync(vm.RecursoId);
            if (recurso == null)
            {
                ModelState.AddModelError("RecursoId", "O recurso selecionado não existe.");
            }
            else if (!recurso.Disponivel)
            {
                ModelState.AddModelError("RecursoId", "Este recurso está marcado como indisponível.");
            }

            if (!await _context.Requisitantes.AnyAsync(r => r.Id == vm.RequisitanteId))
            {
                ModelState.AddModelError("RequisitanteId", "O requisitante selecionado não existe.");
            }
        }

        if (ModelState.IsValid)
        {
            var inicio = vm.DataInicio!.Value.Date;
            var fim = vm.DataFim!.Value.Date;

            var sobreposta = await _context.Requisicoes.AnyAsync(r =>
                r.RecursoId == vm.RecursoId &&
                r.Estado == EstadoRequisicao.Ativa &&
                r.DataInicio <= fim &&
                r.DataFim >= inicio);

            if (sobreposta)
            {
                ModelState.AddModelError(string.Empty, "Este recurso já está requisitado num período que se sobrepõe ao indicado.");
            }
        }

        if (!ModelState.IsValid)
        {
            await PreencherListas(vm);
            return View(vm);
        }

        var requisicao = new Requisicao
        {
            RecursoId = vm.RecursoId,
            RequisitanteId = vm.RequisitanteId,
            DataInicio = vm.DataInicio!.Value.Date,
            DataFim = vm.DataFim!.Value.Date,
            Estado = EstadoRequisicao.Ativa
        };

        _context.Add(requisicao);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Requisição criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id)
    {
        return await AlterarEstado(id, EstadoRequisicao.Devolvida, "Requisição marcada como devolvida.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        return await AlterarEstado(id, EstadoRequisicao.Cancelada, "Requisição cancelada.");
    }

    private async Task<IActionResult> AlterarEstado(int id, EstadoRequisicao novoEstado, string mensagem)
    {
        var requisicao = await _context.Requisicoes.FindAsync(id);
        if (requisicao == null) return NotFound();

        if (requisicao.Estado != EstadoRequisicao.Ativa)
        {
            TempData["Erro"] = "Só é possível alterar o estado de requisições ativas.";
            return RedirectToAction(nameof(Index));
        }

        requisicao.Estado = novoEstado;
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = mensagem;
        return RedirectToAction(nameof(Index));
    }

    private async Task PreencherListas(RequisicaoCreateViewModel vm)
    {
        vm.Recursos = await _context.Recursos
            .Where(r => r.Disponivel)
            .OrderBy(r => r.Codigo)
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Codigo + " - " + r.Designacao
            })
            .ToListAsync();

        vm.Requisitantes = await _context.Requisitantes
            .OrderBy(r => r.Nome)
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Nome + " (" + r.Departamento + ")"
            })
            .ToListAsync();
    }
}