namespace Zoologico.Domain.Entities;

public class Tratamento
{
    public int Id { get; private set; }
    public string Descricao { get; private set; }
    public DateTime DataInicio { get; private set; }
    public DateTime DataFim { get; private set; }
    public string Medicamento { get; private set; }

    public Tratamento(
        int id,
        string descricao,
        DateTime dataInicio,
        DateTime dataFim,
        string medicamento)
    {
        Id = id;
        Descricao = descricao;
        DataInicio = dataInicio;
        DataFim = dataFim;
        Medicamento = medicamento;
    }

    public void FinalizarTratamento()
    {
        DataFim = DateTime.Now;
    }
}