using System;
using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Mapa;
using ProtocoloBiblioteca.Transicao;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Ponto de interação dos puzzles novos: perto dele aparece "[E] rótulo" e o E chama Interagiu.
    /// Funciona por distância, igual à InteracaoNarrativa, e se cala durante diálogos, telas e transições.
    /// O puzzle dono pode trocar o rótulo a qualquer momento (ex.: "Porta sem energia" → "Entrar").
    /// </summary>
    public class PontoPuzzle : MonoBehaviour
    {
        public string rotulo = "Examinar";
        [Min(0.1f)] public float alcance = 1.2f;

        /// <summary>Chamado quando o jogador aperta E dentro do alcance.</summary>
        public event Action Interagiu;

        private Transform jogador;

        private void OnDisable() { GerenciadorDeTransicao.EsconderPrompt(this); }

        private void Update()
        {
            if (jogador == null)
            {
                Movimento mov = FindAnyObjectByType<Movimento>();
                if (mov == null) return;
                jogador = mov.transform;
            }

            bool bloqueado = SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado || EstadoPuzzles.TelaAberta
                             || ModoCamera.Ativo || TerminalBIA.Aberto || HUDMapa.Aberto;
            bool perto = Vector2.Distance(jogador.position, transform.position) <= alcance;
            if (bloqueado || !perto || !MaisProximo()) { GerenciadorDeTransicao.EsconderPrompt(this); return; }

            GerenciadorDeTransicao.MostrarPrompt(this, "[E] " + rotulo, jogador);
            // O terminal fecha com Esc/E no mesmo frame em que fechou: não reabre na hora.
            if (Time.frameCount <= TerminalBIA.UltimoFrameFechado + 1) return;
            if (EntradaDialogo.ConsumirE())
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                Interagiu?.Invoke();
            }
        }

        /// <summary>Com dois pontos no alcance, só o mais perto mostra a indicação.</summary>
        private bool MaisProximo()
        {
            float minha = Vector2.Distance(jogador.position, transform.position);
            foreach (PontoPuzzle outro in FindObjectsByType<PontoPuzzle>(FindObjectsSortMode.None))
            {
                if (outro == this || !outro.isActiveAndEnabled) continue;
                float d = Vector2.Distance(jogador.position, outro.transform.position);
                if (d <= outro.alcance && d < minha) return false;
            }
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, alcance);
        }
    }
}
