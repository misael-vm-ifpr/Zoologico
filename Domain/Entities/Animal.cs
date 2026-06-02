using Zoologico.Domain.Contracts;

namespace Zoologico.Domain.Entities;

public abstract class Animal : IExibirDados
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Especie { get; private set; }
    public Sexo Sexo { get; private set; }
    public DateTime DataNascimento { get; private set; }
    public Setor Setor { get; private set; }

    protected Animal(
        int id,
        string nome,
        string especie,
        Sexo sexo,
        DateTime dataNascimento,
        Setor setor)
    {
        Id = id;
        Nome = nome;
        Especie = especie;
        Sexo = sexo;
        DataNascimento = dataNascimento;
        Setor = setor;
    }

    public int CalcularIdade()
    {
        int idade = DateTime.Now.Year - DataNascimento.Year;

        if (DateTime.Now.DayOfYear < DataNascimento.DayOfYear)
        {
            idade--;
        }

        return idade;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Espécie: {Especie}");
        Console.WriteLine($"Sexo: {Sexo}");
        Console.WriteLine($"Idade: {CalcularIdade()} anos");
    }

    public abstract void EmitirSom();
}