namespace Zoologico.Domain.Entities;

public class Ave : Animal
{
    public bool PodeVoar {get; private set;}
    public string TipoBico {get; private set;}
    
    public Ave(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor, bool podeVoar, string tipoBico) : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        PodeVoar = podeVoar;
        TipoBico = tipoBico;
    }
}