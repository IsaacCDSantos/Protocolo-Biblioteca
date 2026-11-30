using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    public enum NivelAjuda
    {
        [Tooltip("Mensagens de erro explicam cada parte do comando.")] Completa,
        [Tooltip("Mensagens de erro só dizem qual parte está errada.")] Reduzida
    }

    /// <summary>
    /// Dados de um fragmento de memória da BIA: o que o jogador precisa digitar no terminal
    /// e o que a BIA fala. Crie em Project > Create > Protocolo Biblioteca > Fragmento da BIA.
    /// Tudo aqui pode ser ajustado pelo grupo sem mexer no código.
    /// </summary>
    [CreateAssetMenu(menuName = "Protocolo Biblioteca/Fragmento da BIA", fileName = "Fragmento_")]
    public class FragmentoBIA : ScriptableObject
    {
        [Header("Comando esperado:  restaurar --fragmento <nome> --chave <chave>")]
        [Tooltip("Nome digitado depois de --fragmento. Acentos e maiúsculas são ignorados (visão = visao).")]
        public string nome = "visao";
        [Tooltip("Chave digitada depois de --chave. Maiúsculas e hífens são ignorados.")]
        public string chave = "4R7B";
        [Tooltip("Como o nome aparece nas mensagens do terminal.")]
        public string nomeExibido = "VISÃO";

        [Header("Ajuda da BIA")]
        public NivelAjuda nivelAjuda = NivelAjuda.Completa;
        [Tooltip("Falas da BIA quando o terminal abre pela primeira vez para este fragmento.")]
        [TextArea(1, 3)] public string[] apresentacao;
        [Tooltip("Cada vez que o jogador digita 'dica', aparece a próxima. Depois da última, ela se repete. " +
                 "Uma dica pode ser uma sugestão corrompida da BIA, desde que o erro dê para provar com as pistas.")]
        [TextArea(1, 3)] public string[] dicas;

        [Header("Ao restaurar")]
        [Tooltip("Falas da BIA logo depois que o fragmento é restaurado.")]
        [TextArea(1, 3)] public string[] respostaSucesso;
        [Tooltip("Opcional: novo texto do OBJETIVO no topo da tela. Vazio = não muda.")]
        public string novoObjetivo = "";
        [Tooltip("Opcional: marca gravada ao restaurar, para outros sistemas consultarem " +
                 "com EstadoPuzzles.Marcado(\"...\"). Ex.: acervo_liberado")]
        public string marcarAoRestaurar = "";

        [Header("Opção extra (só o fragmento final)")]
        [Tooltip("Opcional: uma opção a mais aceita no comando, ex.: --purgar. Vazio = nenhuma. " +
                 "Depois da restauração, TerminalBIA.UsouOpcaoExtra diz se o jogador usou.")]
        public string opcaoExtra = "";
    }
}
