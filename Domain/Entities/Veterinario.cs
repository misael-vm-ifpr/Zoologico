namespace Zoologico.Domain.Entities;

public class Veterinario : Funcionario
{
    public string CRMV {get; private set;}
    public string Especialidade {get; private set;}

    public Veterinario(int id, string nome, string cpf, string telefone, string turno, string crmv, string especialidade) : base(id, nome, cpf, telefone)
    {
        CRMV = crmv;
        Especialidade = especialidade;
    }
}