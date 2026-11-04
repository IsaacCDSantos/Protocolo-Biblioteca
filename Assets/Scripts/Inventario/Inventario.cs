using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProtocoloBiblioteca.Itens
{
    /// <summary>Um item que o jogador carrega (ex.: chave, cartão, livro).</summary>
    [Serializable]
    public class Item
    {
        public string id;
        public string nome;

        public Item(string id, string nome)
        {
            this.id = id;
            this.nome = nome;
        }
    }

    /// <summary>
    /// Inventário global do jogador. É estático, então continua valendo ao trocar de cena
    /// (ex.: pegar a chave no corredor e usar na Sala BIA).
    /// Uso por outros scripts: Inventario.Tem("chave_sala"), Inventario.Adicionar(...), Inventario.Remover(...).
    /// </summary>
    public static class Inventario
    {
        private static readonly List<Item> itens = new List<Item>();

        // Guarda o que já aconteceu no mundo (item já pego, porta já aberta) para não "voltar" ao recarregar a cena.
        private static readonly HashSet<string> marcados = new HashSet<string>();

        /// <summary>Disparado sempre que um item entra ou sai do inventário.</summary>
        public static event Action Mudou;

        /// <summary>Mensagem curta para o HUD mostrar (ex.: "Você pegou: Chave").</summary>
        public static event Action<string> Aviso;

        public static IReadOnlyList<Item> Itens => itens;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar()
        {
            itens.Clear();
            marcados.Clear();
            Mudou = null;
            Aviso = null;
        }

        public static bool Tem(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            foreach (Item item in itens)
                if (item.id == id) return true;
            return false;
        }

        public static void Adicionar(Item item)
        {
            if (item == null || string.IsNullOrEmpty(item.id) || Tem(item.id)) return;
            itens.Add(item);
            Mudou?.Invoke();
        }

        public static bool Remover(string id)
        {
            int removidos = itens.RemoveAll(i => i.id == id);
            if (removidos > 0) Mudou?.Invoke();
            return removidos > 0;
        }

        public static string NomeDe(string id)
        {
            foreach (Item item in itens)
                if (item.id == id) return item.nome;
            return id;
        }

        public static void Marcar(string chave) { if (!string.IsNullOrEmpty(chave)) marcados.Add(chave); }

        public static bool Marcado(string chave) => !string.IsNullOrEmpty(chave) && marcados.Contains(chave);

        public static void MostrarAviso(string texto) { Aviso?.Invoke(texto); }

        /// <summary>Esvazia tudo (útil ao voltar para o menu principal / novo jogo).</summary>
        public static void Limpar()
        {
            itens.Clear();
            marcados.Clear();
            Mudou?.Invoke();
        }
    }
}
