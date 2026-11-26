using System.ComponentModel.DataAnnotations;

namespace GestaoRequisicoes.Models;

public enum EstadoRequisicao
{
    Ativa,
    Devolvida,
    Cancelada
}

public class Requisicao
{
    public int Id { get; set; }

    [Display(Name = "Recurso")]
    public int RecursoId { get; set; }
    public Recurso? Recurso { get; set; }

    [Display(Name = "Requisitante")]
    public int RequisitanteId { get; set; }
    public Requisitante? Requisitante { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de início")]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "A data de fim é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de fim")]
    public DateTime DataFim { get; set; }

    public EstadoRequisicao Estado { get; set; } = EstadoRequisicao.Ativa;
}