using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    private List<Meta> _metas = new List<Meta>();
    private int _pontuacao = 0;

    public void Iniciar()
    {
        string escolha = "";
        while (escolha != "6")
        {
            ExibirPontuacao();
            Console.WriteLine("\nOpções do Menu:");
            Console.WriteLine(" 1. Criar Nova Meta");
            Console.WriteLine(" 2. Listar Metas");
            Console.WriteLine(" 3. Salvar Metas");
            Console.WriteLine(" 4. Carregar Metas");
            Console.WriteLine(" 5. Registrar Evento");
            Console.WriteLine(" 6. Sair");
            Console.Write("Selecione uma opção: ");
            escolha = Console.ReadLine();

            if (escolha == "1") CriarMeta();
            else if (escolha == "2") ListarMetas();
            else if (escolha == "3") Salvar();
            else if (escolha == "4") Carregar();
            else if (escolha == "5") RegistrarEvento();
        }
    }

    public void ExibirPontuacao()
    {
        int nivel = (_pontuacao / 1000) + 1;
        string titulo = nivel >= 10 ? "Unicórnio Ninja Lendário" : nivel >= 5 ? "Guerreiro Eterno" : nivel >= 3 ? "Aprendiz Focado" : "Iniciante da Missão";
        Console.WriteLine($"\nVocê tem {_pontuacao} pontos - Nível {nivel}: {titulo}");
    }

    public void ListarMetas()
    {
        Console.WriteLine("\nSuas metas são:");
        for (int i = 0; i < _metas.Count; i++) Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesTexto()}");
    }

    public void CriarMeta()
    {
        Console.WriteLine("Qual tipo? 1. Simples 2. Eterna 3. Lista 4. Negativa");
        Console.Write("Escolha: "); string tipo = Console.ReadLine();
        Console.Write("Nome: "); string nome = Console.ReadLine();
        Console.Write("Descrição: "); string desc = Console.ReadLine();
        Console.Write("Pontos: "); int pontos = int.Parse(Console.ReadLine());
        if (tipo == "1") _metas.Add(new MetaSimples(nome, desc, pontos));
        else if (tipo == "2") _metas.Add(new MetaEterna(nome, desc, pontos));
        else if (tipo == "3")
        {
            Console.Write("Quantas vezes? "); int alvo = int.Parse(Console.ReadLine());
            Console.Write("Bônus: "); int bonus = int.Parse(Console.ReadLine());
            _metas.Add(new MetaListaDeTarefas(nome, desc, pontos, alvo, bonus));
        }
        else if (tipo == "4") _metas.Add(new MetaNegativa(nome, desc, pontos));
    }

    public void RegistrarEvento()
    {
        ListarMetas();
        Console.Write("Qual meta? "); int indice = int.Parse(Console.ReadLine()) - 1;
        int ganhos = _metas[indice].RegistrarEvento();
        _pontuacao += ganhos;
        Console.WriteLine($"Você ganhou {ganhos} pontos!");
    }

    public void Salvar()
    {
        Console.Write("Nome do arquivo: "); string arquivo = Console.ReadLine();
        using (StreamWriter saida = new StreamWriter(arquivo))
        {
            saida.WriteLine(_pontuacao);
            foreach (Meta m in _metas) saida.WriteLine(m.ObterRepresentacaoEmTexto());
        }
    }

    public void Carregar()
    {
        Console.Write("Nome do arquivo: "); string arquivo = Console.ReadLine();
        string[] linhas = File.ReadAllLines(arquivo);
        _pontuacao = int.Parse(linhas[0]);
        _metas.Clear();
        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split(":");
            string[] dados = partes[1].Split(",");
            if (partes[0] == "MetaSimples") _metas.Add(new MetaSimples(dados[0], dados[1], int.Parse(dados[2])));
            else if (partes[0] == "MetaEterna") _metas.Add(new MetaEterna(dados[0], dados[1], int.Parse(dados[2])));
            else if (partes[0] == "MetaListaDeTarefas")
            {
                var m = new MetaListaDeTarefas(dados[0], dados[1], int.Parse(dados[2]), int.Parse(dados[4]), int.Parse(dados[6]));
                m.DefinirProgresso(int.Parse(dados[5]), bool.Parse(dados[3]));
                _metas.Add(m);
            }
            else if (partes[0] == "MetaNegativa") _metas.Add(new MetaNegativa(dados[0], dados[1], int.Parse(dados[2])));
        }
    }
}