using Zoologico.Domain.Contracts;

namespace Zoologico.Domain.Entities;

public abstract class Animal : IExibirDados
{
    public int Id {get; private set;}
    public string Nome {get; private set;}
    public string Especie {get; private set;}
    public Sexo Sexo {get; private set;}
    public DateTime DataNascimento {get; private set;}
    public Setor Setor {get; private set;}

    protected Animal(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor)
    {
        Id = id;
        Nome = nome;
        Especie = especie;
        Sexo = sexo;
        DataNascimento = dataNascimento;
        Setor = setor;
    }
}