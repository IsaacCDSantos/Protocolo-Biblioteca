using System;
using UnityEngine;

namespace ProtocoloBiblioteca.Efeitos
{
    /// <summary>Todos os efeitos sonoros do jogo. Para adicionar um novo, inclua aqui e preencha na Biblioteca.</summary>
    public enum Som
    {
        PegarItem,
        PortaAbrir,
        PortaTrancada,
        FragmentoRestaurado,
        TerminalAcerto,
        TerminalErro,
        TerminalTecla,
        DialogoBlip,
        PuzzleAbrir,
        PuzzleFechar,
        BotaoHover,
        BotaoClique,
        AlertaTempo,
        RelogioTic,
        DialogoAvancar
    }

    /// <summary>
    /// Asset que liga cada Som a um ou mais AudioClips.
    /// Criar: Project > botão direito > Create > Protocolo > Biblioteca de Sons.
    /// O arquivo precisa se chamar "BibliotecaDeSons" e ficar dentro de uma pasta Resources.
    /// </summary>
    [CreateAssetMenu(fileName = "BibliotecaDeSons", menuName = "Protocolo/Biblioteca de Sons")]
    public class BibliotecaDeSons : ScriptableObject
    {
        [Serializable]
        public class Entrada
        {
            public Som som;
            [Tooltip("Com mais de um clipe, um é sorteado a cada vez (evita o som repetitivo).")]
            public AudioClip[] clips;
            [Range(0f, 1f)] public float volume = 1f;
            [Tooltip("Tom sorteado entre os dois valores. 1 e 1 = sem variação.")]
            public Vector2 variacaoDeTom = new Vector2(0.95f, 1.05f);
        }

        public Entrada[] entradas;
    }
}
