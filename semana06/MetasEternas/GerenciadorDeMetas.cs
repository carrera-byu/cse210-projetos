public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontuacao;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontuacao = 0;
    }

    public void Iniciar()
    {
        string choice = "";
        while (choice != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Create New Meta");
            Console.WriteLine("  2. List Metas");
            Console.WriteLine("  3. Save Metas");
            Console.WriteLine("  4. Load Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1") CriarMeta();
            else if (choice == "2") ListarDetalhesMetas();
            else if (choice == "3") SalvarMetas();
            else if (choice == "4") CarregarMetas();
            else if (choice == "5") RegistrarEvento();
        }
    }

    public void ExibirInfoJogador()
    {
        Console.WriteLine($"\nVocê tem {_pontuacao} pontos.\n");
    }

    public void ListarNomesMetas()
    {
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNomeCurto()}");
        }
    }

    public void ListarDetalhesMetas()
    {
        Console.WriteLine("\nAs metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
        Console.WriteLine();
    }

    public void CriarMeta()
    {
        Console.WriteLine("The types of Metas are:");
        Console.WriteLine("  1. Simple Meta");
        Console.WriteLine("  2. Eternal Meta");
        Console.WriteLine("  3. Checklist Meta");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string desc = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            _metas.Add(new MetaSimples(name, desc, points));
        }
        else if (type == "2")
        {
            _metas.Add(new MetaEterna(name, desc, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _metas.Add(new MetaDeListaDeTarefas(name, desc, points, target, bonus));
        }
    }

    public void RegistrarEvento()
    {
        ListarNomesMetas();
        Console.Write("Qual meta você cumpriu? ");
        int index = int.Parse(Console.ReadLine()) - 1;
        int earned = _metas[index].RegistrarEvento();
        _pontuacao += earned;
        Console.WriteLine($"Parabéns! Você ganhou {earned} points!");
    }

    public void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para o arquivo de metas? ");
        string filename = Console.ReadLine();
        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine(_pontuacao);
            foreach (Meta g in _metas)
            {
                output.WriteLine(g.ObterRepresentacaoEmTexto());
            }
        }
    }

    public void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para o arquivo de metas? ");
        string filename = Console.ReadLine();
        string[] lines = File.ReadAllLines(filename);
        _pontuacao = int.Parse(lines[0]);
        _metas.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string type = parts[0];
            string[] data = parts[1].Split(",");

            if (type == "MetaSimples")
                _metas.Add(new MetaSimples(data[0], data[1], int.Parse(data[2]), bool.Parse(data[3])));
            else if (type == "MetaEterna")
                _metas.Add(new MetaEterna(data[0], data[1], int.Parse(data[2])));
            else if (type == "MetaDeListaDeTarefas")
                _metas.Add(new MetaDeListaDeTarefas(data[0], data[1], int.Parse(data[2]), int.Parse(data[4]), int.Parse(data[3]), int.Parse(data[5])));
        }
    }
}