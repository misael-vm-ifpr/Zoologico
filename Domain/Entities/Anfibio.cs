namespace Zoologico.Domain.Entities;

public class Anfibio : Animal
{
    public FaseVida FaseVida {get; private set;}
    public bool ViveEmAguaETerra {get; private set;}
    
    public Anfibio(int id, string nome, string especie, Sexo sexo, DateTime dataNascimento, Setor setor, FaseVida faseVida, bool viveEmAguaETerra) : base(id, nome, especie, sexo, dataNascimento, setor)
    {
        FaseVida = faseVida;
        ViveEmAguaETerra = viveEmAguaETerra;
    }
}