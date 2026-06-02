namespace Zoologico.Domain.Entities;

public class RegistroSaude
{
    public int Id { get; private set; }
    public string DataRegistro { get; private set; }
    public double Peso { get; private set; }
    public StatusAnimal Status { get; private set; }
    public string Observacao { get; private set; }

    public RegistroSaude(
        int id,
        string dataRegistro,
        double peso,
        StatusAnimal status,
        string observacao)
    {
        Id = id;
        DataRegistro = dataRegistro;
        Peso = peso;
        Status = status;
        Observacao = observacao;
    }

    public void AtualizarStatus(StatusAnimal status)
    {
        Status = status;
    }
}