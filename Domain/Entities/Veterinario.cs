namespace Zoologico.Domain.Entities;

public class Veterinario : Funcionario
{
    public string CRMV { get; private set; }
    public string Especialidade { get; private set; }

    public Veterinario(
        int id,
        string nome,
        string cpf,
        string telefone,
        string crmv,
        string especialidade)
        : base(id, nome, cpf, telefone)
    {
        CRMV = crmv;
        Especialidade = especialidade;
    }

    public void AvaliarAnimal(Animal animal)
    {
        Console.WriteLine($"{Nome} avaliou o animal {animal.Nome}.");
    }

    public void PrescreverTratamento(Tratamento tratamento)
    {
        Console.WriteLine($"{Nome} prescreveu o tratamento: {tratamento.Descricao}");
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine($"CRMV: {CRMV}");
        Console.WriteLine($"Especialidade: {Especialidade}");
    }
}