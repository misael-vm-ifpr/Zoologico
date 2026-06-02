namespace Zoologico.Domain.Entities;

public class Alimentacao
{
    public int Id { get; private set; }
    public string TipoAlimento { get; private set; }
    public double Quantidade { get; private set; }
    public string Horario { get; private set; }

    public Alimentacao(
        int id,
        string tipoAlimento,
        double quantidade,
        string horario)
    {
        Id = id;
        TipoAlimento = tipoAlimento;
        Quantidade = quantidade;
        Horario = horario;
    }

    public void RegistrarAlimentacao()
    {
        Console.WriteLine(
            $"Alimentação registrada: {Quantidade}kg de {TipoAlimento} às {Horario}.");
    }
}