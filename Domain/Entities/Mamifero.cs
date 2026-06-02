namespace Zoologico.Domain.Entities;

public class Mamifero : Animal
{
    public string TipoPelagem { get; private set; }
    public int TempoGestacao { get; private set; }

    public Mamifero(
        int id,
        string nome,
        string especie,
        Sexo sexo,
        DateTime dataNascimento,
        Setor setor,
        string tipoPelagem,
        int tempoGestacao)
        : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        TipoPelagem = tipoPelagem;
        TempoGestacao = tempoGestacao;
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Som de mamífero");
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine($"Tipo de Pelagem: {TipoPelagem}");
        Console.WriteLine($"Tempo de Gestação: {TempoGestacao} dias");
    }
}