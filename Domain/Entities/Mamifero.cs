namespace Zoologico.Domain.Entities;

public class Mamifero : Animal
{
    public string TipoPelagem {get; private set;}
    public int TempoGestacao {get; private set;}
    
    public Mamifero(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor, string tipoPelagem, int tempoGestacao) : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        TipoPelagem = tipoPelagem;
        TempoGestacao = tempoGestacao;
    }
}