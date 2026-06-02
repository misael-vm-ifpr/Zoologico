namespace Zoologico.Domain.Entities;

public class Setor
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public int CapacidadeMaxima { get; private set; }

    public Setor(int id, string nome, string descricao, int capacidadeMaxima)
    {
        Id = id;
        Nome = nome;
        Descricao = descricao;
        CapacidadeMaxima = capacidadeMaxima;
    }

    public bool VerificarDisponibilidade()
    {
        return CapacidadeMaxima > 0;
    }
}