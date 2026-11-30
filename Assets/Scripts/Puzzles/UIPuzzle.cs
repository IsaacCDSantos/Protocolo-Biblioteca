using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Puzzles
{
    public enum TeclaPuzzle { E, Esc, Enter, T, C, Cima, Baixo, Esquerda, Direita, Backspace }

    /// <summary>
    /// Peças de interface e teclado compartilhadas pelos puzzles 3, 4 e 5 e pela tela final.
    /// Tudo é montado por código (não precisa de prefab), no mesmo estilo do terminal da BIA.
    /// </summary>
    public static class UIPuzzle
    {
        public static readonly Color CorFundo = new Color32(8, 16, 28, 245);
        public static readonly Color CorBorda = new Color32(74, 144, 226, 255);
        public static readonly Color CorTexto = new Color32(214, 228, 245, 255);
        public static readonly Color CorTitulo = new Color32(125, 218, 255, 255);
        public static readonly Color CorRodape = new Color32(150, 166, 186, 255);

        // ---------------------------------------------------------------- teclado

        public static bool Apertou(TeclaPuzzle tecla)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            if (k == null) return false;
            switch (tecla)
            {
                case TeclaPuzzle.E: return k.eKey.wasPressedThisFrame;
                case TeclaPuzzle.Esc: return k.escapeKey.wasPressedThisFrame;
                case TeclaPuzzle.Enter: return k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
                case TeclaPuzzle.T: return k.tKey.wasPressedThisFrame;
                case TeclaPuzzle.C: return k.cKey.wasPressedThisFrame;
                case TeclaPuzzle.Cima: return k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame;
                case TeclaPuzzle.Baixo: return k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame;
                case TeclaPuzzle.Esquerda: return k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;
                case TeclaPuzzle.Direita: return k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;
                case TeclaPuzzle.Backspace: return k.backspaceKey.wasPressedThisFrame;
            }
            return false;
#else
            switch (tecla)
            {
                case TeclaPuzzle.E: return Input.GetKeyDown(KeyCode.E);
                case TeclaPuzzle.Esc: return Input.GetKeyDown(KeyCode.Escape);
                case TeclaPuzzle.Enter: return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
                case TeclaPuzzle.T: return Input.GetKeyDown(KeyCode.T);
                case TeclaPuzzle.C: return Input.GetKeyDown(KeyCode.C);
                case TeclaPuzzle.Cima: return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
                case TeclaPuzzle.Baixo: return Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
                case TeclaPuzzle.Esquerda: return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
                case TeclaPuzzle.Direita: return Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
                case TeclaPuzzle.Backspace: return Input.GetKeyDown(KeyCode.Backspace);
            }
            return false;
#endif
        }

        /// <summary>Letras e números digitados neste frame (para o teclado do cofre).</summary>
        public static string LetrasDigitadas()
        {
            string s = "";
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            if (k == null) return s;
            for (Key key = Key.A; key <= Key.Z; key++)
                if (k[key].wasPressedThisFrame) s += (char)('A' + (key - Key.A));
            for (Key key = Key.Digit1; key <= Key.Digit0; key++)
                if (k[key].wasPressedThisFrame) s += key == Key.Digit0 ? '0' : (char)('1' + (key - Key.Digit1));
            for (Key key = Key.Numpad0; key <= Key.Numpad9; key++)
                if (k[key].wasPressedThisFrame) s += (char)('0' + (key - Key.Numpad0));
#else
            foreach (char c in Input.inputString)
                if (char.IsLetterOrDigit(c)) s += char.ToUpperInvariant(c);
#endif
            return s;
        }

        // ---------------------------------------------------------------- interface

        public static Canvas CriarCanvas(string nome, int ordem, Transform pai = null)
        {
            GameObject go = new GameObject(nome, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            if (pai != null) go.transform.SetParent(pai, false);
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = ordem;
            CanvasScaler escala = go.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        /// <summary>Retângulo colorido ancorado no centro do pai.</summary>
        public static RectTransform Caixa(string nome, Transform pai, Vector2 tamanho, Color cor, Vector2 posicao = default)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(pai, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tamanho;
            rt.anchoredPosition = posicao;
            Image img = go.GetComponent<Image>();
            img.color = cor;
            img.raycastTarget = false;
            return rt;
        }

        /// <summary>Painel de "monitor": borda azul e fundo escuro. Devolve o retângulo interno.</summary>
        public static RectTransform Monitor(Transform pai, Vector2 tamanho, out RectTransform externo)
        {
            externo = Caixa("Monitor", pai, tamanho, CorBorda);
            return Caixa("Tela", externo, tamanho - new Vector2(6f, 6f), CorFundo);
        }

        /// <summary>Escurece a tela inteira atrás do painel.</summary>
        public static RectTransform FundoEscuro(Transform pai, float alfa = 0.72f)
        {
            RectTransform rt = Caixa("Escurecer", pai, Vector2.zero, new Color(0f, 0f, 0f, alfa));
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            return rt;
        }

        /// <summary>Texto preso às bordas do pai, com margens (esquerda, baixo, direita, cima).</summary>
        public static TextMeshProUGUI Texto(string nome, Transform pai, float tamanho, Vector4 margens,
                                            TextAlignmentOptions alinhamento = TextAlignmentOptions.TopLeft)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(margens.x, margens.y);
            rt.offsetMax = new Vector2(-margens.z, -margens.w);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize = tamanho;
            t.color = CorTexto;
            t.alignment = alinhamento;
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>Monta a janela padrão dos puzzles: título, corpo e rodapé.</summary>
        public static GameObject Janela(string nome, Vector2 tamanho, out TextMeshProUGUI titulo,
                                        out TextMeshProUGUI corpo, out TextMeshProUGUI rodape, int ordem = 30500)
        {
            Canvas canvas = CriarCanvas(nome, ordem);
            FundoEscuro(canvas.transform);
            RectTransform tela = Monitor(canvas.transform, tamanho, out _);
            titulo = Texto("Titulo", tela, 24f, new Vector4(28f, tamanho.y - 64f, 28f, 18f));
            titulo.color = CorTitulo;
            titulo.fontStyle = FontStyles.Bold;
            corpo = Texto("Corpo", tela, 21f, new Vector4(28f, 58f, 28f, 66f));
            corpo.textWrappingMode = TextWrappingModes.Normal;
            rodape = Texto("Rodape", tela, 16f, new Vector4(28f, 14f, 28f, tamanho.y - 48f), TextAlignmentOptions.BottomLeft);
            rodape.color = CorRodape;
            canvas.gameObject.SetActive(false);
            return canvas.gameObject;
        }

        // ---------------------------------------------------------------- sprites simples

        /// <summary>Sprite de livro em pixel art (gerado por código), na cor da capa.</summary>
        public static Sprite Livro(Color capa)
        {
            const int w = 12, h = 16;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            Color escura = capa * 0.6f; escura.a = 1f;
            Color papel = new Color32(236, 228, 205, 255);
            Color contorno = new Color32(20, 18, 24, 255);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = capa;
                    if (x == 0 || y == 0 || x == w - 1 || y == h - 1) c = contorno;
                    else if (x == 1 || x == 2) c = escura;                   // lombada
                    else if (x == w - 2 && y > 1 && y < h - 2) c = papel;    // páginas
                    else if (y == h - 5 && x > 3 && x < w - 3) c = papel;   // etiqueta
                    tex.SetPixel(x, y, c);
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
        }

        /// <summary>Folha de papel pequena (bilhete, ficha).</summary>
        public static Sprite Papel()
        {
            const int w = 10, h = 12;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            Color papel = new Color32(240, 232, 200, 255);
            Color linha = new Color32(150, 150, 170, 255);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = papel;
                    if (x == 0 || y == 0 || x == w - 1 || y == h - 1) c = new Color32(60, 55, 50, 255);
                    else if (y % 3 == 0 && x > 1 && x < w - 2) c = linha;
                    tex.SetPixel(x, y, c);
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
        }

        public static string Cor(Color c, string texto) => "<color=#" + ColorUtility.ToHtmlStringRGB(c) + ">" + texto + "</color>";
    }
}
