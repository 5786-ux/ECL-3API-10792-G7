using System.ComponentModel.DataAnnotations;

namespace GestaoRequisicoes.ViewModels;

public class RecursoEstadoItem
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Designacao { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Disponivel { get; set; }
    public bool Requisitado { get; set; }
    public string? Requisitante { get; set; }
    public DateTime? DataFim { get; set; }
}

public class DisponibilidadeViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "Data a consultar")]
    public DateTime Data { get; set; }

    public List<RecursoEstadoItem> Recursos { get; set; } = new();
}