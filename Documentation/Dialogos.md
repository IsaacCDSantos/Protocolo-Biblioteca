# Diálogos de Protocolo Biblioteca

Roteiro e guia de integração da abertura, das conversas com a BIA e dos pensamentos de Paulo Afonso nos dois cenários existentes. Conteúdo baseado no GDD e inspirado no storyboard revisado fornecidos pelo grupo.

## Como experimentar

Abra Assets/Scenes/MainMenu.unity no Unity, entre no modo Play e clique em Jogar. Paulo começa dormindo junto à mesa à direita, passa para a pose de pé e apresenta os cinco pensamentos da abertura. A transição visual do despertar é simples, com pose estática e pequeno movimento, sem uma animação quadro a quadro.

- WASD ou setas: movimentar Paulo.
- E perto de objetos, terminais e portas: interagir.
- E durante uma fala: revelar o texto inteiro; pressionar novamente: próxima fala.
- Setas para cima e para baixo nas perguntas da BIA: selecionar; E: confirmar.
- Escolher “Vou explorar a biblioteca” encerra a conversa e devolve o movimento.

A abertura só acontece uma vez por tentativa. Voltar da sala da BIA preserva a conversa inicial e as pistas lidas. Clicar em Jogar novamente inicia uma nova tentativa. O progresso narrativo é mantido apenas durante a partida atual, sem salvamento em disco.

## Limites desta etapa

Há 21 sequências, 55 falas e 14 pontos de observação, além do terminal da BIA. As interações comentam o cenário e a anotação altera uma pergunta disponível. Os puzzles, a coleta dos cinco fragmentos, o relógio das 6h, o apagão e os finais ainda precisam dos sistemas correspondentes. As falas explicam esses elementos da história; conversar não concede fragmentos nem abre novas áreas.

A revelação sobre a saída e o Arquivo Zero foi reservada para a continuação. O storyboard é uma referência visual; o GDD atual orienta os fatos da história, inclusive a presença da equipe de segurança no desfecho.

## Como editar e integrar

Edite as falas em Assets/Resources/Dialogos/roteiro.json, mantendo os identificadores id. Cada fala aceita personagem, texto e pensamento. O texto é simples, sem marcação de formatação. Este documento registra a versão entregue; mudanças posteriores no JSON devem ser refletidas nele.

Nas cenas, DialogosDaCena contém o sistema e os pontos de interesse. Cada InteracaoNarrativa permite ajustar a posição, o alcance, o rótulo e o identificador da conversa pelo Inspector. Os pontos usam proximidade, aproveitando os objetos desenhados nos fundos. O terminal da BIA fica na bancada de telas azuis, aproximando-se pela direita da porta de retorno.

Em SistemaDialogo, Caracteres Por Segundo ajusta a velocidade do texto; zero mostra a fala completa. AberturaBiblioteca expõe a pose dormindo e as posições sentado e em pé. O sprite da abertura está em Assets/Sprites/Personagem/PauloDormindo.png, com óculos redondos e chinelos azuis, preservando os sprites originais.

O sistema de puzzles pode chamar EstadoNarrativo.DefinirFragmentos(quantidade), entre zero e cinco, para alterar a orientação da BIA quando já houver recuperação. Esse método não substitui o sistema de coleta. EstadoNarrativo.NovaPartida() limpa a tentativa. As transições existentes continuam responsáveis pelas portas e pelo fade.

Tools > Protocolo Biblioteca > Configurar diálogos nas cenas refaz as ligações nas duas cenas, sem duplicar os pontos. Salve qualquer edição aberta antes de usar. As posições de pontos já existentes são preservadas; rótulos, alcance e identificadores voltam aos valores do configurador.

## Roteiro

### abertura

**Paulo — pensamento:** Onde estou?

**Paulo — pensamento:** Que horas são?

**Paulo — pensamento:** Nossa, ainda estou na biblioteca.

**Paulo — pensamento:** E já está tudo fechado.

**Paulo — pensamento:** Será que dá pra sair daqui?

### mesa

**Paulo — pensamento:** Era pra ser só uma pausa nos estudos...

**Paulo — pensamento:** Meu celular descarregou. Justo agora.

### saida_fechada

**Paulo — pensamento:** A porta não abre. Tem um painel eletrônico ao lado.

**Paulo — pensamento:** Talvez eu encontre algum terminal que ainda funcione.

### estante_catalogo

**Paulo — pensamento:** Cada livro tem um código na lombada. Deve existir uma ordem aqui.

### estante_livros

**Paulo — pensamento:** Tantos livros... Preciso saber o que procurar antes de sair puxando tudo.

### estante_consulta

**Paulo — pensamento:** Um catálogo de consulta ajudaria a encontrar alguma coisa nessas estantes.

### janela

**Paulo — pensamento:** O campus está tão quieto... Nem parece o mesmo lugar de algumas horas atrás.

### banco

**Paulo — pensamento:** Melhor não sentar. Um cochilo já foi suficiente por hoje.

### planta

**Paulo — pensamento:** A planta parece bem tranquila com essa situação. Queria conseguir também.

### computador

**Paulo — pensamento:** A tela está apagada. Só os equipamentos da BIA parecem continuar ligados.

### servidores

**Paulo — pensamento:** Essas luzes ainda estão acesas. Deve haver energia de reserva.

### cadernos

**Paulo — pensamento:** Livros e cadernos de consulta. Vou prestar atenção às anotações e aos códigos.

### aviso

**Paulo — pensamento:** Tem uma anotação entre os papéis: “Não confie na BIA.”

**Paulo — pensamento:** Quem escreveu isso? Melhor conferir o que ela me disser.

### sofa

**Paulo — pensamento:** Parece confortável. Péssima ideia, Paulo. Eu preciso sair daqui.

### bia_primeiro_contato

**BIA:** Você está aí? Eu preciso de ajuda.

**Paulo:** Estou. Quem está falando?

**BIA:** B... BIA. Biblioteca Inteligente de Apoio. Identificação recuperada.

**Paulo:** Eu sou o Paulo. Dormi estudando e agora a porta não abre.

**BIA:** Posso ajudar com o acesso. Mas meus registros estão... incompletos.

**Paulo:** Incompletos como?

**BIA:** Minha memória foi corrompida. Preciso recuperar cinco fragmentos.

**BIA:** Às seis da manhã, a sincronização automática tornará essa corrupção permanente.

**Paulo:** Então você precisa de mim aqui fora, e eu preciso de você nesse sistema.

**BIA:** Sim. Procure registros pela biblioteca. E confira minhas orientações... posso confundir informações.

**Paulo:** Certo. Vamos por partes. Ainda tenho algumas perguntas.

### bia_saida

**Paulo:** Você consegue abrir a saída?

**BIA:** Eu reconheço o sistema de acesso. Preciso recuperar os registros antes de orientar você.

**Paulo:** Vou procurar. Se encontrar alguma coisa sobre a porta, me avise.

**BIA:** Eu aviso, Paulo.

### bia_memoria

**Paulo:** Esses fragmentos são peças de computador?

**BIA:** São registros. Podem estar em livros, documentos e computadores.

**BIA:** Cada registro recuperado devolve parte das minhas funções. Ainda não consigo localizar todos.

**Paulo:** Então vou precisar ligar as pistas, não só procurar objetos.

### bia_dica

**Paulo:** O que eu observo primeiro?

**BIA:** Os códigos dos livros e os registros de consulta podem ajudar.

**BIA:** Acho que a ordem é pelo título... Não. Esse registro está incompleto.

**Paulo:** Vou conferir as etiquetas e o catálogo antes de seguir essa ideia.

**BIA:** Sim. Use o que encontrar no ambiente para verificar.

### bia_progresso

**BIA:** Os registros recuperados estão ajudando. Já consigo organizar melhor as informações.

**Paulo:** Se alguma pista não combinar com o que você lembra, a gente confere de novo.

**BIA:** Combinado. Não quero que você confunda uma suposição minha com uma certeza.

### bia_aviso

**Paulo:** Encontrei um papel dizendo para não confiar em você.

**BIA:** Um papel...? Eu não consigo recuperar o contexto desse registro.

**Paulo:** Alguém esteve aqui antes de mim?

**BIA:** Há registros de outros usuários. As informações dessa noite estão incompletas.

**Paulo:** Vou continuar procurando. E vou conferir as respostas.

### bia_despedida

**Paulo:** Vou dar uma olhada na biblioteca. Depois volto aqui.

**BIA:** Estarei neste terminal, Paulo.

## Origem da pose da abertura

Gerada com a ferramenta integrada image_gen, usando o sprite do projeto e a folha de referência enviada pelo usuário. Direção final do prompt: manter o mesmo estudante em pixel art, camisa branca, calça clara e cabelo castanho; criar uma única pose de corpo inteiro sentado, debruçado e dormindo sobre uma mesa invisível, voltado para a direita; usar óculos redondos e chinelos azuis de tiras, com os dedos visíveis; fundo realmente transparente, sem mesa, cadeira, cenário ou texto. A primeira geração foi corrigida para substituir os tênis e os óculos retangulares. Apenas a imagem corrigida foi integrada ao projeto.
