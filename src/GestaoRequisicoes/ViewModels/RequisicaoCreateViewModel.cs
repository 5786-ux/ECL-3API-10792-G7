using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoRequisicoes.ViewModels;

public class RequisicaoCreateViewModel
{
    [Display(Name = "Recurso")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um recurso.")]
    public int RecursoId { get; set; }

    [Display(Name = "Requisitante")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um requisitante.")]
    public int RequisitanteId { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de início")]
    public DateTime? DataInicio { get; set; }

    [Required(ErrorMessage = "A data de fim é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de fim")]
    public DateTime? DataFim { get; set; }

    public IEnumerable<SelectListItem>? Recursos { get; set; }
    public IEnumerable<SelectListItem>? Requisitantes { get; set; }
}