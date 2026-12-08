import pathlib
replacements = [
    ("ChecklistGoal", "MetaDeListaDeTarefas"),
    ("SimpleGoal", "MetaSimples"),
    ("EternalGoal", "MetaEterna"),
    ("GoalManager", "GerenciadorDeMetas"),
    ("GetStringRepresentation", "ObterRepresentacaoEmTexto"),
    ("GetDetailsString", "ObterDetalhesEmTexto"),
    ("GetShortName", "ObterNomeCurto"),
    ("DisplayPlayerInfo", "ExibirInfoJogador"),
    ("ListGoalDetails", "ListarDetalhesMetas"),
    ("ListGoalNames", "ListarNomesMetas"),
    ("CreateGoal", "CriarMeta"),
    ("SaveGoals", "SalvarMetas"),
    ("LoadGoals", "CarregarMetas"),
    ("RecordEvent", "RegistrarEvento"),
    ("IsComplete", "EstaConcluida"),
    ("_amountCompleted", "_quantidadeConcluida"),
    ("_isComplete", "_estaConcluida"),
    ("_shortName", "_nomeCurto"),
    ("_description", "_descricao"),
    ("_points", "_pontos"),
    ("_score", "_pontuacao"),
    ("_goals", "_metas"),
    ("_target", "_metaAlvo"),
    ("_bonus", "_bonus"),
    ("Goal", "Meta"),
    ("Start()", "Iniciar()"),
    ("manager", "gerenciador"),
]
for p in pathlib.Path('.').glob('*.cs'):
    t = p.read_text(encoding='utf-8-sig')
    for old, new in replacements:
        t = t.replace(old, new)
    p.write_text(t, encoding='utf-8')
    print('cambiado', p)
