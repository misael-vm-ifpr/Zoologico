namespace Zoologico.Domain.Entities;

public class Reptil : Animal
{
    public bool Venenoso {get; private set;}
    public string TipoEscama {get; private set;}
    
    public Reptil(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor, bool venenoso, string tipoEscama) : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        Venenoso = venenoso;
        TipoEscama = tipoEscama;
    }
}