using UnityEngine;

namespace ProtocoloBiblioteca.Itens
{
    /// <summary>
    /// Desenha sprites provisórios em pixel art (chave e porta) por código,
    /// para a demo funcionar sem depender de arte. Depois é só trocar o Sprite no SpriteRenderer.
    /// </summary>
    public static class SpritesProvisorios
    {
        // . = transparente | o = contorno | c = cor principal | b = brilho | m = madeira escura
        private static readonly string[] chave =
        {
            "................",
            "................",
            "..oooo..........",
            ".obbcco.........",
            "ocb..cco........",
            "oc....co........",
            "oc....cooooooooo",
            "occ..cccccccccco",
            ".occcco.oco.oco.",
            "..oooo..oco.oco.",
            "........ooo.ooo.",
            "................",
            "................",
            "................",
            "................",
            "................",
        };

        private static readonly string[] portaFechada =
        {
            "oooooooooooooooo",
            "ommmmmmmmmmmmmmo",
            "omccccccccccccmo",
            "omcmmmmmmmmmmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmmmmmmmmmmcmo",
            "omccccccccccccmo",
            "omccccccccccccmo",
            "omccccccccccccmo",
            "omcccccccccbbcmo",
            "omcccccccccbbcmo",
            "omcccccccccoocmo",
            "omccccccccccccmo",
            "omccccccccccccmo",
            "omcmmmmmmmmmmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmccccccccmcmo",
            "omcmmmmmmmmmmcmo",
            "omccccccccccccmo",
            "omccccccccccccmo",
            "omccccccccccccmo",
            "ommmmmmmmmmmmmmo",
            "oooooooooooooooo",
            "oooooooooooooooo",
        };

        private static readonly string[] portaAberta =
        {
            "oooooooooooooooo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "om............mo",
            "oooooooooooooooo",
            "oooooooooooooooo",
        };

        private static readonly Color Contorno = new Color32(26, 20, 18, 255);
        private static readonly Color Dourado = new Color32(242, 196, 66, 255);
        private static readonly Color Brilho = new Color32(255, 240, 170, 255);
        private static readonly Color Madeira = new Color32(122, 74, 44, 255);
        private static readonly Color MadeiraEscura = new Color32(78, 46, 28, 255);
        private static readonly Color Macaneta = new Color32(242, 196, 66, 255);

        private static Sprite cacheChave, cacheFechada, cacheAberta;

        public static Texture2D TexturaChave() => Desenhar(chave, Dourado, Brilho);
        public static Texture2D TexturaPortaFechada() => Desenhar(portaFechada, Madeira, Macaneta);
        public static Texture2D TexturaPortaAberta() => Desenhar(portaAberta, Madeira, Macaneta);

        // 16 px por unidade: chave fica com 1 unidade, porta com 1 x 2 unidades.
        public static Sprite Chave() => cacheChave != null ? cacheChave : (cacheChave = CriarSprite(TexturaChave(), 0.5f));
        public static Sprite PortaFechada() => cacheFechada != null ? cacheFechada : (cacheFechada = CriarSprite(TexturaPortaFechada(), 0f));
        public static Sprite PortaAberta() => cacheAberta != null ? cacheAberta : (cacheAberta = CriarSprite(TexturaPortaAberta(), 0f));

        private static Sprite CriarSprite(Texture2D tex, float pivoY)
        {
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, pivoY), 16f);
        }

        private static Texture2D Desenhar(string[] linhas, Color principal, Color brilho)
        {
            int altura = linhas.Length;
            int largura = linhas[0].Length;
            Texture2D tex = new Texture2D(largura, altura, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            for (int y = 0; y < altura; y++)
            {
                string linha = linhas[altura - 1 - y]; // textura começa embaixo
                for (int x = 0; x < largura; x++)
                {
                    Color cor;
                    switch (linha[x])
                    {
                        case 'o': cor = Contorno; break;
                        case 'c': cor = principal; break;
                        case 'b': cor = brilho; break;
                        case 'm': cor = MadeiraEscura; break;
                        default: cor = Color.clear; break;
                    }
                    tex.SetPixel(x, y, cor);
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
