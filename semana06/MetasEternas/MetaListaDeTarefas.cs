public class MetaListaDeTarefas : Meta
{
    private int _quantidadeAlvo;
    private int _quantidadeAtual = 0;
    private int _bonus;
    public MetaListaDeTarefas(string nome, string descricao, int pontos, int alvo, int bonus) : base(nome, descricao, pontos)
    {
        _quantidadeAlvo = alvo;
        _bonus = bonus;
    }
    public override int RegistrarEvento()
    {
        if (_estaCompleta) return 0;
        _quantidadeAtual++;
        if (_quantidadeAtual >= _quantidadeAlvo)
        {
            _estaCompleta = true;
            return _pontos + _bonus;
        }
        return _pontos;
    }
    public override string ObterDetalhesTexto()
    {
        string marca = _estaCompleta ? "[X]" : "[ ]";
        return $"{marca} {_nome} ({_descricao}) -- Concluída {_quantidadeAtual}/{_quantidadeAlvo} vezes";
    }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaListaDeTarefas:{_nome},{_descricao},{_pontos},{_estaCompleta},{_quantidadeAlvo},{_quantidadeAtual},{_bonus}";
    }
    public void DefinirProgresso(int atual, bool completa)
    {
        _quantidadeAtual = atual;
        _estaCompleta = completa;
    }
}