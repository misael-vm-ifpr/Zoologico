namespace Zoologico.Domain.Entities;

public class Ave : Animal
{
    public bool PodeVoar { get; private set; }
    public string TipoBico { get; private set; }

    public Ave(
        int id,
        string nome,
        string especie,
        Sexo sexo,
        DateTime dataNascimento,
        Setor setor,
        bool podeVoar,
        string tipoBico)
        : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        PodeVoar = podeVoar;
        TipoBico = tipoBico;
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Piu piu!");
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine($"Pode voar: {PodeVoar}");
        Console.WriteLine($"Tipo de bico: {TipoBico}");
    }
}