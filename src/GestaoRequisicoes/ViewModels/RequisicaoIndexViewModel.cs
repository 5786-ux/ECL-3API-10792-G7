using GestaoRequisicoes.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoRequisicoes.ViewModels;

public class RequisicaoIndexViewModel
{
    public int? RecursoId { get; set; }
    public int? RequisitanteId { get; set; }
    public EstadoRequisicao? Estado { get; set; }

    public IEnumerable<SelectListItem> Recursos { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Requisitantes { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> Estados { get; set; } = new List<SelectListItem>();

    public List<Requisicao> Requisicoes { get; set; } = new();
}