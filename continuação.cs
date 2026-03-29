using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, string> grupos = new Dictionary<string, string>();
    static Dictionary<string, double> cargas = new Dictionary<string, double>();
    static Dictionary<string, int> repeticoes = new Dictionary<string, int>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1: AdicionarExercicio(); break;
                case 2: ListarExercicios(); break;
                case 3: BuscarExercicio(); break;
                case 4: FiltrarGrupo(); break;
                case 5: CalcularCargaTotal(); break;
                case 6: ExercicioMaisPesado(); break;
                case 7: RemoverExercicio(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }

    static void AdicionarExercicio()
    {
        string nome;
        do
        {
            Console.Write("Nome do exercício: ");
            nome = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(nome));

        if (grupos.ContainsKey(nome))
        {
            Console.WriteLine("Esse exercício já existe!");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga;
        while (true)
        {
            Console.Write("Carga (kg): ");
            if (double.TryParse(Console.ReadLine(), out carga) && carga >= 0)
                break;
            Console.WriteLine("Valor inválido!");
        }

        int reps;
        while (true)
        {
            Console.Write("Repetições: ");
            if (int.TryParse(Console.ReadLine(), out reps) && reps >= 1)
                break;
            Console.WriteLine("Valor inválido!");
        }

        grupos[nome] = grupo;
        cargas[nome] = carga;
        repeticoes[nome] = reps;

        Console.WriteLine("Exercício adicionado com sucesso!");
    }

    static void ListarExercicios()
    {
        if (grupos.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        foreach (var nome in grupos.Keys)
        {
            Console.WriteLine($"{nome} - {grupos[nome]} - {cargas[nome]} kg - {repeticoes[nome]} reps");
        }
    }

    static void BuscarExercicio()
    {
        if (grupos.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        if (!grupos.ContainsKey(nome))
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        Console.WriteLine($"{nome} - {grupos[nome]} - {cargas[nome]} kg - {repeticoes[nome]} reps");
    }

    static void FiltrarGrupo()
    {
        if (grupos.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var filtrados = grupos
            .Where(x => x.Value.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase));

        if (!filtrados.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        foreach (var item in filtrados)
        {
            Console.WriteLine(item.Key);
        }
    }

    static void CalcularCargaTotal()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double total = cargas.Values.Sum();
        Console.WriteLine($"Carga total: {total} kg");
    }

    static void ExercicioMaisPesado()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        var max = cargas.OrderByDescending(x => x.Value).First();

        Console.WriteLine($"Mais pesado: {max.Key} - {max.Value} kg");
    }

    static void RemoverExercicio()
    {
        if (grupos.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome do exercício: ");
        string nome = Console.ReadLine();

        if (!grupos.ContainsKey(nome))
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        grupos.Remove(nome);
        cargas.Remove(nome);
        repeticoes.Remove(nome);

        Console.WriteLine("Exercício removido com sucesso!");
    }
}
