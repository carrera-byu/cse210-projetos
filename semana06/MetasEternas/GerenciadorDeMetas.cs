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
        string escolha = "";
        while (escolha != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Criar Nova Meta");
            Console.WriteLine("  2. Listar Metas");
            Console.WriteLine("  3. Salvar Metas");
            Console.WriteLine("  4. Carregar Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");
            escolha = Console.ReadLine();

            if (escolha == "1") CriarMeta();
            else if (escolha == "2") ListarDetalhesMetas();
            else if (escolha == "3") SalvarMetas();
            else if (escolha == "4") CarregarMetas();
            else if (escolha == "5") RegistrarEvento();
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
        Console.WriteLine("Os tipos de Metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine();
        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine();
        Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
        int pontos = int.Parse(Console.ReadLine());

        if (tipo == "1") _metas.Add(new MetaSimples(nome, descricao, pontos));
        else if (tipo == "2") _metas.Add(new MetaEterna(nome, descricao, pontos));
        else if (tipo == "3")
        {
            Console.Write("Quantas vezes essa meta precisa ser cumprida para ganhar um bônus? ");
            int alvo = int.Parse(Console.ReadLine());
            Console.Write("Qual é o bônus por cumpri-la tantas vezes? ");
            int bonus = int.Parse(Console.ReadLine());
            _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, alvo, bonus));
        }
    }

    public void RegistrarEvento()
    {
        ListarNomesMetas();
        Console.Write("Qual meta você cumpriu? ");
        int indice = int.Parse(Console.ReadLine()) - 1;
        int ganhos = _metas[indice].RegistrarEvento();
        _pontuacao += ganhos;
        Console.WriteLine($"Parabéns! Você ganhou {ganhos} pontos!");
    }

    public void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para o arquivo de metas? ");
        string nomeArquivo = Console.ReadLine();
        using (StreamWriter saida = new StreamWriter(nomeArquivo))
        {
            saida.WriteLine(_pontuacao);
            foreach (Meta m in _metas)
            {
                saida.WriteLine(m.ObterRepresentacaoEmTexto());
            }
        }
    }

    public void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para o arquivo de metas? ");
        string nomeArquivo = Console.ReadLine();
        string[] linhas = File.ReadAllLines(nomeArquivo);
        _pontuacao = int.Parse(linhas[0]);
        _metas.Clear();

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split(":");
            string tipo = partes[0];
            string[] dados = partes[1].Split(",");

            if (tipo == "MetaSimples")
                _metas.Add(new MetaSimples(dados[0], dados[1], int.Parse(dados[2]), bool.Parse(dados[3])));
            else if (tipo == "MetaEterna")
                _metas.Add(new MetaEterna(dados[0], dados[1], int.Parse(dados[2])));
            else if (tipo == "MetaDeListaDeTarefas")
                _metas.Add(new MetaDeListaDeTarefas(dados[0], dados[1], int.Parse(dados[2]), int.Parse(dados[4]), int.Parse(dados[3]), int.Parse(dados[5])));
        }
    }
}