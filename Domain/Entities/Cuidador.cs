namespace Zoologico.Domain.Entities;

public class Cuidador : Funcionario
{
    public string Turno {get; private set;}

    public Cuidador(int id, string nome, string cpf, string telefone, string turno) : base(id, nome, cpf, telefone)
    {
        Turno = turno;
    }
}