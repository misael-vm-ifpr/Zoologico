using Zoologico.Domain.Contracts;

namespace Zoologico.Domain.Entities;

public abstract class Funcionario : IExibirDados
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string CPF { get; private set; }
    public string Telefone { get; private set; }

    protected Funcionario(int id, string nome, string cpf, string telefone)
    {
        Id = id;
        Nome = nome;
        CPF = cpf;
        Telefone = telefone;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"CPF: {CPF}");
        Console.WriteLine($"Telefone: {Telefone}");
    }
}