<div align="center">

# 📚 Protocolo: Biblioteca

**Jogo 2D de exploração e puzzles em pixel art, feito na Unity.**
Você adormeceu estudando. Agora a biblioteca está trancada, a energia caiu e só uma IA corrompida pode te ajudar a sair... se você conseguir confiar nela.

![Unity](https://img.shields.io/badge/Unity-6000.3.24f1-black?logo=unity&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/URP-17.3.0-blue)
![Input System](https://img.shields.io/badge/Input%20System-1.20.0-purple)
![Linguagem](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Plataforma](https://img.shields.io/badge/Plataforma-Windows-0078D6?logo=windows&logoColor=white)
![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)

</div>

---

## 📑 Sumário

- [Sobre o jogo](#-sobre-o-jogo)
- [História](#-história)
- [Finais](#-finais)
- [Como jogar](#-como-jogar)
- [Controles](#-controles)
- [Mecânicas e sistemas](#-mecânicas-e-sistemas)
- [Mapa da biblioteca](#-mapa-da-biblioteca)
- [Puzzles](#-puzzles)
- [Terminal da BIA](#-terminal-da-bia)
- [Tecnologias](#-tecnologias)
- [Como executar o projeto](#-como-executar-o-projeto)
- [Estrutura de pastas](#-estrutura-de-pastas)
- [Ferramentas de editor](#-ferramentas-de-editor)
- [Como editar o conteúdo](#-como-editar-o-conteúdo)
- [Status do desenvolvimento](#-status-do-desenvolvimento)
- [Equipe](#-equipe)
- [Créditos de assets](#-créditos-de-assets)

---

## 🎮 Sobre o jogo

**Protocolo: Biblioteca** é um jogo 2D visto de cima, com arte em pixel art, em que o jogador controla **Paulo**, um estudante que cochila na Biblioteca Central da Universidade de Fortaleza (Unifor) e acorda de madrugada, com tudo fechado e sem energia.

Para escapar, Paulo precisa explorar as salas, resolver puzzles e ajudar a **BIA** (Biblioteca Inteligente de Apoio), a IA do prédio, a recuperar a própria memória. O problema é que a BIA está corrompida, e nem tudo que ela diz é confiável. Conferir as informações no ambiente faz parte do jogo.

**Destaques**

- Exploração de várias salas conectadas, com transições suaves e mapa do térreo
- Puzzles baseados em observação e dedução (câmeras de segurança, catálogo de livros, relógio)
- Terminal de comandos estilo hacker para conversar com a BIA e restaurar fragmentos de memória
- Narrativa com falas, pensamentos e escolhas nas perguntas à BIA
- Contagem regressiva em tempo real: o amanhecer é o prazo final
- Trilha ambiente, efeitos sonoros e passos que variam com o ambiente

### Ficha técnica

| | |
|---|---|
| **Gênero** | Aventura narrativa, escape room, investigação e resolução de puzzles |
| **Perspectiva** | 2D top-down, pixel art |
| **Plataforma** | PC (Windows) |
| **Público-alvo** | A partir de 10 anos |
| **Engine** | Unity |
| **Contexto** | Projeto acadêmico, sem custos diretos, feito com ferramentas gratuitas (metodologia cascata) |

---

## 🕯️ História

Paulo dormiu sobre os livros e acordou com a biblioteca fechada. A porta principal não abre e há um painel eletrônico ao lado. O celular descarregou.

Ao encontrar um terminal ainda funcionando, ele fala com a **BIA**, uma IA com a memória corrompida. Ela precisa recuperar **cinco fragmentos** de memória antes das **6h da manhã**, quando a sincronização automática tornará a corrupção permanente. Em troca, pode ajudar Paulo com o sistema de acesso.

Pelo caminho aparece um aviso anônimo: **"Não confie na BIA."**

> 💡 O **Arquivo Zero** é uma área ficcional criada para o jogo e não corresponde a nenhuma sala real da biblioteca. As revelações que acontecem nele fazem parte da continuação da história.

---

## 🎬 Finais

O desfecho depende de duas condições independentes: **se Paulo escapa antes do amanhecer** e **se o jogador decide restaurar a BIA**, removendo a corrupção dela. Escolhas nos diálogos também alteram falas da BIA e detalhes das cenas finais.

| Final | Condição | Resumo |
|---|---|---|
| **1. Nova Edição** | Escapa e restaura a BIA | Final principal. A BIA, livre da corrupção, abre a saída e continua ativa e íntegra |
| **2. Arquivo Corrompido** | Escapa e não restaura a BIA | Paulo sai ao amanhecer, mas a corrupção da BIA se torna permanente |
| **3. Acervo Perdido** | Não escapa e não restaura a BIA | A equipe de segurança encontra Paulo dentro do prédio e a BIA permanece corrompida |

> ⏰ Se o tempo acabar, ocorre a condição de falha e a tentativa pode ser reiniciada.

---

## ▶️ Como jogar

1. Abra o jogo e clique em **Jogar** no menu principal.
2. Paulo começa dormindo na mesa de estudos. Aguarde a abertura (os pensamentos iniciais) e então o movimento é liberado.
3. Explore as salas, examine objetos e procure pistas.
4. Resolva os puzzles para obter os códigos de restauração dos fragmentos.
5. Use o terminal da BIA para restaurar os fragmentos antes do prazo.

A abertura acontece uma vez por tentativa. Clicar em **Jogar** novamente inicia uma nova partida. O progresso vale apenas durante a partida atual, **sem salvamento em disco**.

---

## ⌨️ Controles

| Ação | Tecla |
|---|---|
| Mover Paulo | `W` `A` `S` `D` ou setas |
| Interagir (objetos, portas, terminais, itens) | `E` |
| Abrir ou fechar o mapa do térreo | `M` |
| Diálogo: revelar o texto inteiro / avançar | `E` |
| Perguntas da BIA: escolher opção | `↑` `↓` e `E` para confirmar |
| Abrir o terminal da BIA em um puzzle resolvido | `T` |
| Terminal: enviar comando | `Enter` |
| Terminal: repetir o último comando | `↑` |
| Terminal: sair | `Esc` |
| Relógio: mover o ponteiro dos minutos | Arrastar com o mouse |
| Relógio: confirmar o horário | `Enter` |

---

## ⚙️ Mecânicas e sistemas

| Sistema | O que faz |
|---|---|
| **Movimento** | Movimento com animação (parado, andando de lado, de costas) e sons de passos |
| **Diálogos** | Sistema com falas, pensamentos, efeito de digitação e perguntas com opções. O roteiro fica em JSON |
| **Interações narrativas** | Pontos por proximidade, com rótulo e alcance ajustáveis no Inspector |
| **Transição entre salas** | Fade, carregamento assíncrono e posicionamento do jogador no ponto de entrada correto |
| **Inventário** | Itens coletáveis (como chaves) e portas trancadas que exigem um item |
| **Mapa (HUD)** | Mapa do térreo com marcador da sala atual |
| **Tempo do jogo** | Relógio de 0h00 às 6h00, que passa em 30 minutos reais. O horário é lido por vários sistemas |
| **Modo câmera** | Overlay de câmera de segurança (REC, horário, chiado, tom de cor) reutilizável em todas as salas |
| **Fragmentos da BIA** | Estado de restauração dos fragmentos e contagem de progresso (0 a 5) |
| **Apagão** | Salas com versão de fundo iluminada por luz de emergência (`_Apagao`) |
| **Oclusão de estantes** | O personagem passa por trás e pela frente dos móveis conforme a posição |
| **Música e áudio** | Música de fundo em loop e ajuste de volume (geral e música) pelas configurações |
| **Menu principal** | Jogar, Configurações (volume geral, volume da música, mudo, tela cheia), Créditos e Sair |

---

## 🗺️ Mapa da biblioteca

| Sala | Cena | Descrição |
|---|---|---|
| **Área de Estudos** | `CenaInicial` | Ponto de partida. Mesas, banco com janela, planta e a saída principal fechada |
| **Sala da BIA** | `SalaBIA` | Servidores e o terminal da BIA |
| **Sala de Consulta** | `SalaConsulta` | Computadores do catálogo. Liga a Área de Estudos ao Acervo Geral |
| **Acervo Geral** | `AcervoGeral` | Estantes numeradas e canto de leitura |
| **Banheiro** | `Banheiro` | Área de serviço, com o puzzle de calibração da câmera |
| **Central da Elétrica** | `CentralEletrica` | Sala nova, conectada à Área de Estudos |
| **Arquivo Zero** | `SalaArquivo0` | Área ficcional dos registros originais do projeto BIA, conectada à Central da Elétrica |

O GDD prevê um cenário distribuído entre térreo e 1º andar. Por enquanto só o térreo está implementado. A Central da Elétrica foi criada pela equipe e não está descrita no GDD original.

As portas funcionam com `E`. Um esboço do layout está em [`Documentation/Mapa-Terreo-Layout-Esboco.png`](Documentation/Mapa-Terreo-Layout-Esboco.png).

---

## 🧩 Puzzles

### 1. Calibração (Banheiro)
O espelho é um painel da BIA que mostra a **CAM 02**. A gravação tem diferenças em relação ao banheiro real. O jogador interage com os objetos até a cena ficar igual à imagem. Cada acerto reduz o chiado da câmera e cada erro aumenta. Quando calibrado, a imagem revela uma chave espelhada, e o jogador abre o terminal da BIA com `T`.
**Fragmento recuperado:** `visão`

### 2. Catálogo (Sala de Consulta)
O computador exibe registros de livros, cada um com um campo corrompido. A localização correta só aparece na câmera da sala (**CAM 03**), como uma anotação em tinta invisível. Cada registro corrigido revela uma parte da chave, na ordem do catálogo. Com tudo corrigido, `T` abre o terminal da BIA.
**Fragmento recuperado:** `índice`

### 3. Relógio
O jogador arrasta o ponteiro dos minutos com o mouse (o ponteiro das horas acompanha, como em um relógio real) e confirma com `Enter`. Se acertar, o compartimento abre e o fragmento aparece. Se errar, o relógio treme e um evento permite à BIA dar uma dica.

---

## 💻 Terminal da BIA

Os fragmentos são restaurados em um terminal de comandos. Digite o nome do fragmento e a chave encontrada no puzzle:

```text
paulo@biblioteca:~$ restaurar --fragmento <nome> --chave <código>
```

| Comando | Função |
|---|---|
| `restaurar --fragmento <nome> --chave <código>` | Tenta restaurar um fragmento |
| `ajuda` | Lista os comandos |
| `dica` | A BIA dá uma dica (que pode estar corrompida) |
| `limpar` | Limpa a tela do terminal |
| `sair` ou `Esc` | Fecha o terminal |

> ⚠️ A BIA pode errar. Confira as dicas com o que você vê no ambiente.

---

## 🛠️ Tecnologias

| Tecnologia | Uso |
|---|---|
| **Unity 6** (`6000.3.24f1`) | Engine do jogo |
| **Universal Render Pipeline (URP) 17.3.0** | Renderização 2D |
| **Input System 1.20.0** | Entrada de teclado e mouse |
| **uGUI 2.0.0 + TextMesh Pro** | Interface, menus e textos |
| **Timeline 1.8.13** | Pacote do projeto |
| **C#** | Toda a lógica do jogo |
| **JSON** | Roteiro dos diálogos |

---

## 🚀 Como executar o projeto

### Pré-requisitos

- [Unity Hub](https://unity.com/download)
- Unity Editor **6000.3.24f1** (a mesma versão do projeto, para evitar problemas de compatibilidade)

### Passo a passo

```bash
# 1. Clone o repositório
git clone https://github.com/<usuario>/Protocolo-Biblioteca.git
```

1. No Unity Hub, clique em **Add** e selecione a pasta do projeto.
2. Abra com a versão **6000.3.24f1**. Na primeira abertura a Unity recria a pasta `Library`, o que pode demorar.
3. Abra a cena `Assets/Scenes/MainMenu.unity`.
4. Clique em **Play** e depois em **Jogar**.

> Para testar uma sala isolada, abra a cena dela (por exemplo `SalaConsulta`). Algumas informações da partida só existem se você começar pelo menu.

### Gerar um build (Windows)

1. Vá em **File > Build Profiles** e escolha o perfil **Windows**.
2. Confirme que as cenas estão na lista, com `MainMenu` em primeiro.
3. Clique em **Build** e escolha a pasta de saída.

---

## 📁 Estrutura de pastas

```text
Protocolo-Biblioteca/
├── Assets/
│   ├── Animator Control/      # Animator e animações do personagem
│   ├── Audio/                 # Música, ambientes, passos e efeitos
│   ├── Dados/Puzzles/         # Fragmentos da BIA (ScriptableObjects)
│   ├── Editor/                # Ferramentas do editor (Tools > Protocolo Biblioteca)
│   ├── Prefabs/               # Personagem, relógio e objetos de cenário por sala
│   ├── Resources/             # Diálogos (JSON), mapa, overlay de câmera, terminal, tela de derrota
│   ├── Scenes/                # Cenas do jogo
│   ├── Scripts/               # Código C# por sistema
│   │   ├── Cenario/           # Oclusão e ocultação atrás de estantes
│   │   ├── Dialogos/          # Sistema de diálogo, abertura e estado narrativo
│   │   ├── Inventario/        # Inventário, itens e portas trancadas
│   │   ├── Mapa/              # HUD do mapa
│   │   ├── Menu/              # Menu principal e configurações
│   │   ├── Movimento/         # Movimento e passos
│   │   ├── Musica/            # Música de fundo
│   │   ├── Puzzles/           # Terminal da BIA, câmera, calibração, catálogo
│   │   ├── Relogio/           # Tempo do jogo e puzzle do relógio
│   │   └── Transicao/         # Portas, pontos de entrada e fade entre cenas
│   ├── Settings/              # Configurações de URP e perfis de build
│   └── Sprites/               # Fundos, personagem, puzzles e relógio
├── Documentation/             # Roteiro dos diálogos e esboço do mapa
├── Packages/                  # Dependências da Unity
└── ProjectSettings/           # Configurações do projeto
```

---

## 🧰 Ferramentas de editor

O projeto traz ferramentas em **Tools > Protocolo Biblioteca** que montam cenas e puzzles automaticamente.

| Menu | Função |
|---|---|
| **Criar Cena do Menu Principal** | Gera a cena do menu |
| **Criar Cena do Relógio** | Gera a cena de teste do relógio |
| **Configurar diálogos nas cenas** | Refaz as ligações de diálogo nas cenas sem duplicar pontos |
| **Criar livro na estante (cena aberta)** | Adiciona um livro à estante da cena aberta |
| **Puzzles > 1 a 5** | Monta a base dos puzzles, o puzzle do banheiro e o do catálogo, e gera as artes do catálogo e do banheiro |
| **Puzzles > Testar no Play** | Abre o terminal e a câmera direto no Play para teste |
| **Sala BIA > Ajustar colisões** | Ajusta e salva as colisões da Sala da BIA |
| **Colisões > Sala Arquivo 0 / Central Elétrica** | Ajusta e salva as colisões das duas salas novas |

> ⚠️ Salve a cena aberta antes de usar as ferramentas. A opção **Recriar prefabs** desfaz ajustes feitos manualmente nos prefabs.

---

## ✍️ Como editar o conteúdo

### Falas e diálogos
Edite `Assets/Resources/Dialogos/roteiro.json`, mantendo os identificadores `id`. Cada fala aceita `personagem`, `texto` e `pensamento`. O texto é simples, sem formatação. O roteiro completo está documentado em [`Documentation/Dialogos.md`](Documentation/Dialogos.md).

### Pontos de interação
Cada `InteracaoNarrativa` permite ajustar posição, alcance, rótulo e a conversa associada pelo Inspector.

### Velocidade do texto
No `SistemaDialogo`, o campo **Caracteres Por Segundo** controla a digitação. Com valor zero, a fala aparece completa.

### Tempo da partida
No objeto `TempoDoJogo`, ajuste a duração real, o horário inicial e o prazo. Os campos de teste (multiplicador e debug) devem ficar desativados na versão final.

### Novos fragmentos
Fragmentos são ScriptableObjects em `Assets/Dados/Puzzles/` (nome, chave, falas da BIA, dicas e mensagens de sucesso). O progresso é contado em `EstadoNarrativo` (0 a 5).

### Nova sala
1. Crie a cena e adicione-a em **Build Profiles**.
2. Adicione uma `PortaTransicao` (cena de destino e ponto de entrada) e um `PontoDeEntrada`.
3. Adicione os pontos de interação e inclua a sala no `HUDMapa`, se ela aparecer no mapa.

---

## 🧭 Status do desenvolvimento

**Já implementado**

- [x] Menu principal (Jogar, Configurações, Créditos, Sair)
- [x] Abertura narrativa e sistema de diálogos
- [x] Movimento, animações e sons de passos
- [x] Transição entre salas com fade
- [x] Mapa do térreo (HUD)
- [x] Inventário, itens e portas trancadas
- [x] Terminal da BIA e restauração de fragmentos
- [x] Puzzles do banheiro, do catálogo e do relógio
- [x] Modo câmera de segurança
- [x] Tempo do jogo (contagem até as 6h)
- [x] Música de fundo e efeitos sonoros
- [x] Salas Central da Elétrica e Sala Arquivo 0 (portas e colisões)

**Em andamento / a fazer**

- [ ] Integrar a tela de derrota quando o tempo acabar
- [ ] Tela de vitória e desfecho da saída
- [ ] Decisão de restaurar a BIA e os 3 finais do GDD (Nova Edição, Arquivo Corrompido, Acervo Perdido)
- [ ] Revelação no Arquivo Zero e anotações do usuário anterior
- [ ] Diário de pistas e painel de status da BIA com os 5 fragmentos (previstos na UI do GDD)
- [ ] Velocidade de texto ajustável pelo jogador (acessibilidade do GDD)
- [ ] Evolução visual da BIA (de distorcida a estável) e um tema musical por final
- [ ] Completar os 5 fragmentos (hoje há 2 com puzzle ligado ao terminal)
- [ ] Ligar o fragmento do relógio ao progresso da BIA
- [ ] Interações, diálogos e puzzles da Central da Elétrica e da Sala Arquivo 0
- [ ] Incluir as duas salas novas no mapa
- [ ] Trocar as artes provisórias pela arte final
- [ ] Revisão de áudio e balanceamento do tempo
- [ ] Build final e testes do início ao fim

---

## 👥 Equipe

| Integrante | GitHub |
|---|---|
| **Davi Martins** | [@davimartins7](https://github.com/davimartins7) |
| **Paulo Afonso** | [@PauloAfonso12](https://github.com/PauloAfonso12) |
| **Davi Lima** | [@davilimao](https://github.com/davilimao) |
| **Isaac Coelho** | [@IsaacCDSantos](https://github.com/IsaacCDSantos) |
| **Ighor Lima** | [@IghorLimaHB](https://github.com/IghorLimaHB) |

---

## 🎵 Créditos de assets

- **Footsteps – Essentials** e **Horror Ambient Album**: pacotes de áudio usados nos passos e na ambientação. Confira as licenças em `Assets/Audio`.
- **TextMesh Pro**: fontes e shaders do pacote da Unity (licenças em `Assets/TextMesh Pro`).
- Artes dos cenários, personagem e puzzles: produzidas para o projeto pela equipe.

> Ajuste esta seção se algum asset tiver sido adicionado ou removido antes da entrega.

---

<div align="center">

</div>
