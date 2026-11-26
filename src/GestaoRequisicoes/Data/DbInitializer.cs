using GestaoRequisicoes.Models;

namespace GestaoRequisicoes.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Recursos.Any() || context.Requisitantes.Any() || context.Requisicoes.Any())
        {
            return;
        }

        var recursos = new List<Recurso>
        {
            new() { Codigo = "PORT-01", Designacao = "Portátil Dell", Tipo = "Portátil", Disponivel = true },
            new() { Codigo = "PORT-02", Designacao = "Portátil HP", Tipo = "Portátil", Disponivel = true },
            new() { Codigo = "PROJ-01", Designacao = "Projetor Epson", Tipo = "Projetor", Disponivel = true },
            new() { Codigo = "PROJ-02", Designacao = "Projetor BenQ", Tipo = "Projetor", Disponivel = true },
            new() { Codigo = "COL-01", Designacao = "Colunas Bluetooth", Tipo = "Áudio", Disponivel = true }
        };

        var requisitantes = new List<Requisitante>
        {
            new() { Nome = "Requisitante 1", Email = "req1@eclisboa.net", Departamento = "Informática" },
            new() { Nome = "Requisitante 2", Email = "req2@eclisboa.net", Departamento = "Gestão" },
            new() { Nome = "Requisitante 3", Email = "req3@eclisboa.net", Departamento = "Línguas" },
            new() { Nome = "Requisitante 4", Email = "req4@eclisboa.net", Departamento = "Matemática" },
            new() { Nome = "Requisitante 5", Email = "req5@eclisboa.net", Departamento = "Design" }
        };

        context.Recursos.AddRange(recursos);
        context.Requisitantes.AddRange(requisitantes);
        context.SaveChanges();

        var hoje = DateTime.Today;

        context.Requisicoes.AddRange(
            new Requisicao { RecursoId = recursos[0].Id, RequisitanteId = requisitantes[0].Id, DataInicio = hoje.AddDays(-2), DataFim = hoje.AddDays(3), Estado = EstadoRequisicao.Ativa },
            new Requisicao { RecursoId = recursos[2].Id, RequisitanteId = requisitantes[1].Id, DataInicio = hoje.AddDays(5), DataFim = hoje.AddDays(8), Estado = EstadoRequisicao.Ativa },
            new Requisicao { RecursoId = recursos[1].Id, RequisitanteId = requisitantes[2].Id, DataInicio = hoje.AddDays(-10), DataFim = hoje.AddDays(-7), Estado = EstadoRequisicao.Devolvida },
            new Requisicao { RecursoId = recursos[4].Id, RequisitanteId = requisitantes[3].Id, DataInicio = hoje.AddDays(1), DataFim = hoje.AddDays(2), Estado = EstadoRequisicao.Cancelada },
            new Requisicao { RecursoId = recursos[3].Id, RequisitanteId = requisitantes[4].Id, DataInicio = hoje, DataFim = hoje.AddDays(1), Estado = EstadoRequisicao.Ativa }
        );
        context.SaveChanges();
    }
}