using System.ComponentModel.DataAnnotations;

namespace GestaoRequisicoes.Models;

public class Recurso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O código é obrigatório.")]
    [StringLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A designação é obrigatória.")]
    [StringLength(100)]
    public string Designacao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O tipo é obrigatório.")]
    [StringLength(50)]
    public string Tipo { get; set; } = string.Empty;

    public bool Disponivel { get; set; } = true;
}