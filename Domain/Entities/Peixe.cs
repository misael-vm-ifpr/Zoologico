namespace Zoologico.Domain.Entities;

public class Peixe : Animal
{
    public TipoAgua TipoAgua {get; private set;}
    public bool PossuiEscamas {get; private set;}
    
    public Peixe(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor, TipoAgua tipoAgua, bool possuiEscamas) : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        TipoAgua = tipoAgua;
        PossuiEscamas = possuiEscamas;
    }
}