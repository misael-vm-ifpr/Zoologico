using Zoologico.Domain.Entities;

namespace Zoologico;

class Program
{
    static void Main(string[] args)
    {
        // Criando um setor
        Setor setorMamiferos = new Setor(
            1,
            "Mamíferos",
            "Área destinada aos mamíferos",
            20
        );

        // Criando um animal
        Mamifero leao = new Mamifero(
            1,
            "Simba",
            "Leão",
            Sexo.Macho,
            new DateTime(2020, 5, 10),
            setorMamiferos,
            "Curta",
            110
        );

        // Criando um cuidador
        Cuidador cuidador = new Cuidador(
            1,
            "João",
            "12345678900",
            "42999999999",
            "Manhã"
        );

        // Criando um veterinário
        Veterinario veterinario = new Veterinario(
            2,
            "Carlos",
            "98765432100",
            "42988888888",
            "CRMV-12345",
            "Animais Silvestres"
        );

        // Criando um registro de saúde
        RegistroSaude registroSaude = new RegistroSaude(
            1,
            DateTime.Now.ToString("dd/MM/yyyy"),
            180.5,
            StatusAnimal.Saudavel,
            "Animal saudável"
        );

        // Criando alimentação
        Alimentacao alimentacao = new Alimentacao(
            1,
            "Carne",
            5.0,
            "14:00"
        );

        // Criando tratamento
        Tratamento tratamento = new Tratamento(
            1,
            "Infecção na pata",
            DateTime.Now,
            DateTime.Now.AddDays(10),
            "Antibiótico"
        );

        Console.WriteLine("==================================");
        Console.WriteLine("       SISTEMA ZOOLÓGICO");
        Console.WriteLine("==================================");
        Console.WriteLine();

        Console.WriteLine("DADOS DO ANIMAL:");
        leao.ExibirDados();

        Console.WriteLine();
        Console.Write("Som emitido: ");
        leao.EmitirSom();

        Console.WriteLine();
        Console.WriteLine("DADOS DO CUIDADOR:");
        cuidador.ExibirDados();

        Console.WriteLine();
        cuidador.AlimentarAnimal(leao);
        cuidador.LimparSetor(setorMamiferos);

        Console.WriteLine();
        Console.WriteLine("DADOS DO VETERINÁRIO:");
        veterinario.ExibirDados();

        Console.WriteLine();
        veterinario.AvaliarAnimal(leao);
        veterinario.PrescreverTratamento(tratamento);

        Console.WriteLine();
        Console.WriteLine("REGISTRO DE SAÚDE:");
        Console.WriteLine($"Status atual: {registroSaude.Status}");

        registroSaude.AtualizarStatus(StatusAnimal.Em_observacao);

        Console.WriteLine($"Novo status: {registroSaude.Status}");

        Console.WriteLine();
        Console.WriteLine("ALIMENTAÇÃO:");
        alimentacao.RegistrarAlimentacao();

        Console.WriteLine();
        Console.WriteLine("TRATAMENTO:");
        Console.WriteLine($"Data fim original: {tratamento.DataFim}");

        tratamento.FinalizarTratamento();

        Console.WriteLine($"Data fim atualizada: {tratamento.DataFim}");

        Console.WriteLine();
        Console.WriteLine("==================================");
        Console.WriteLine("       FIM DA DEMONSTRAÇÃO");
        Console.WriteLine("==================================");
    }
}