namespace Zoologico.Domain.Entities;

public class Cuidador : Funcionario
{
    public string Turno { get; private set; }

    public Cuidador(
        int id,
        string nome,
        string cpf,
        string telefone,
        string turno)
        : base(id, nome, cpf, telefone)
    {
        Turno = turno;
    }

    public void AlimentarAnimal(Animal animal)
    {
        Console.WriteLine($"{Nome} alimentou o animal {animal.Nome}.");
    }

    public void LimparSetor(Setor setor)
    {
        Console.WriteLine($"{Nome} limpou o setor {setor.Nome}.");
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine($"Turno: {Turno}");
    }
}