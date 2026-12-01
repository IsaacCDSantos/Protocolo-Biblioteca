using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Efeitos;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Progresso dos puzzles na partida atual e trava do jogador enquanto uma tela de puzzle
    /// (terminal, câmera, catálogo...) estiver aberta. Não altera nenhum sistema do grupo:
    /// trava o personagem pela propriedade pública SistemaDialogo.Sequencia, como o RelogioVisao faz.
    /// </summary>
    public static class EstadoPuzzles
    {
        private static readonly HashSet<string> restaurados = new HashSet<string>();
        private static readonly HashSet<string> marcas = new HashSet<string>();
        // Chaves aceitas pelo terminal, na ordem em que os fragmentos foram restaurados.
        private static readonly List<KeyValuePair<string, string>> chaves = new List<KeyValuePair<string, string>>();
        private static int telasAbertas;
        private static SistemaDialogo sistemaTravado;

        /// <summary>Disparado com o nome (normalizado) do fragmento restaurado.</summary>
        public static event Action<string> FragmentoRestaurado;

        /// <summary>Verdadeiro enquanto o terminal, a câmera ou outra tela de puzzle estiver aberta.</summary>
        public static bool TelaAberta => telasAbertas > 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void NovaPartida()
        {
            restaurados.Clear();
            marcas.Clear();
            chaves.Clear();
            telasAbertas = 0;
            sistemaTravado = null;
            FragmentoRestaurado = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Registrar()
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            SceneManager.sceneLoaded += AoCarregarCena;
        }

        private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
        {
            if (modo != LoadSceneMode.Single) return;
            telasAbertas = 0;   // as telas da cena anterior foram destruídas junto com ela
            sistemaTravado = null;
        }

        // ---------------------------------------------------------------- fragmentos

        public static bool Restaurado(string fragmento) => restaurados.Contains(Normalizar(fragmento));

        /// <summary>Quantos fragmentos foram restaurados nesta partida.</summary>
        public static int TotalRestaurados => restaurados.Count;

        /// <summary>Guarda a chave aceita (o registro de restauração do Arquivo Zero mostra a lista).</summary>
        public static void RegistrarChave(string fragmento, string chave)
        {
            string id = Normalizar(fragmento);
            if (string.IsNullOrEmpty(id) || restaurados.Contains(id)) return;
            chaves.Add(new KeyValuePair<string, string>(id, chave ?? ""));
        }

        /// <summary>(fragmento, chave) na ordem de restauração.</summary>
        public static IReadOnlyList<KeyValuePair<string, string>> Chaves => chaves;

        /// <summary>Marca o fragmento como restaurado e soma 1 em EstadoNarrativo.Fragmentos.</summary>
        public static bool Restaurar(string fragmento)
        {
            string id = Normalizar(fragmento);
            if (string.IsNullOrEmpty(id) || !restaurados.Add(id)) return false;
            EstadoNarrativo.DefinirFragmentos(EstadoNarrativo.Fragmentos + 1);
            FragmentoRestaurado?.Invoke(id);
            Sons.Tocar(Som.FragmentoRestaurado);
            return true;
        }

        // ---------------------------------------------------------------- marcas (ex.: "acervo_liberado")

        public static void Marcar(string chave) { if (!string.IsNullOrEmpty(chave)) marcas.Add(chave); }
        public static void Desmarcar(string chave) { if (!string.IsNullOrEmpty(chave)) marcas.Remove(chave); }
        public static bool Marcado(string chave) => !string.IsNullOrEmpty(chave) && marcas.Contains(chave);

        // ---------------------------------------------------------------- trava do jogador

        public static void Travar()
        {
            if (telasAbertas == 0) Sons.Tocar(Som.PuzzleAbrir);
            telasAbertas++;
            if (sistemaTravado == null) sistemaTravado = UnityEngine.Object.FindAnyObjectByType<SistemaDialogo>();
            if (sistemaTravado != null) sistemaTravado.Sequencia = true;
        }

        public static void Soltar()
        {
            bool tinhaTela = telasAbertas > 0;
            telasAbertas = Mathf.Max(0, telasAbertas - 1);
            if (telasAbertas > 0) return;
            if (tinhaTela) Sons.Tocar(Som.PuzzleFechar);
            if (sistemaTravado != null) sistemaTravado.Sequencia = false;
            sistemaTravado = null;
        }

        // ---------------------------------------------------------------- texto

        /// <summary>Minúsculas, sem acentos e sem espaços nas pontas ("Visão " vira "visao").</summary>
        public static string Normalizar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            string decomposto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(decomposto.Length);
            foreach (char c in decomposto)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
