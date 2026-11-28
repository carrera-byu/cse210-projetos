using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class Atividade
{
    // RUBRICA: privadas, solo _duracao es protected porque las hijas lo necesitan
    private string _nome;
    private string _descricao;
    protected int _duracao;

    public string Nome
    {
        get { return _nome; }
    }

    public Atividade(string nome, string descricao, int duracao)
    {
        _nome = nome;
        _descricao = descricao;
        _duracao = duracao;
    }

    // Constructor para cuando las hijas no pasan duración al inicio
    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
        _duracao = 0;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo à Atividade de {_nome}");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();
        Console.Write($"Quanto tempo, em segundos, você gostaria para a sua sessão? ");
        _duracao = int.Parse(Console.ReadLine());
        Console.Clear();
        Console.WriteLine("Prepare-se para começar...");
        ExibirProgresso(3);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem!");
        ExibirProgresso(3);
        Console.WriteLine($"Você completou mais {_duracao} segundos da Atividade de {_nome}.");
        ExibirProgresso(3);
    }

    // RUBRICA 5 pts: Animação com retrocesso \b \b
    // Antes solo ponía "..." ahora hace spinner | / - \
    public void ExibirProgresso(int segundos)
    {
        List<string> animacao = new List<string> { "|", "/", "-", "\\", "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int i = 0;
        while (DateTime.Now < fim)
        {
            Console.Write(animacao[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;
            if (i >= animacao.Count)
            {
                i = 0;
            }
        }
        Console.WriteLine();
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
        Console.WriteLine();
    }

    // RUBRICA 7 pts: Criatividade - salva log.txt
    public void SalvarLog()
    {
        string log = $"{DateTime.Now}: {_nome} - {_duracao} segundos";
        File.AppendAllText("log.txt", log + Environment.NewLine);
    }
}