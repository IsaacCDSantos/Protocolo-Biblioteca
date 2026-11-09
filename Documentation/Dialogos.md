# Diálogos de Protocolo Biblioteca

Guia da abertura, das conversas com a BIA e das interações nos espaços da biblioteca. Conteúdo baseado no GDD e inspirado no storyboard revisado fornecidos pelo grupo.

## Como experimentar

Abra Assets/Scenes/MainMenu.unity no Unity, entre no modo Play e clique em Jogar. Paulo começa dormindo de costas na mesa com o livro aberto, à direita. A pose tem uma respiração suave antes de ele despertar, se afastar da cadeira e apresentar os cinco pensamentos da abertura.

- WASD ou setas: movimentar Paulo.
- M durante a exploração: abrir ou fechar o mapa do térreo. O círculo amarelo indica a sala atual.
- E perto de objetos, terminais e portas: interagir.
- E durante uma fala: revelar o texto inteiro; pressionar novamente: próxima fala.
- Setas para cima e para baixo nas perguntas da BIA: selecionar. E: confirmar.
- Escolher “Vou explorar a biblioteca” encerra a conversa e devolve o movimento.

A abertura só acontece uma vez por tentativa. Voltar da sala da BIA preserva a conversa inicial e as pistas lidas. Clicar em Jogar novamente inicia uma nova tentativa. O progresso narrativo é mantido apenas durante a partida atual, sem salvamento em disco.

## Espaços da biblioteca

- A saída principal fica fechada na parede à esquerda da Área de Estudos, ao lado do banco com a janela de vidro.
- A Sala de Consulta reúne os computadores usados para localizar exemplares. Os monitores estão desligados durante o apagão. A entrada fica no fundo da Área de Estudos, ao lado da porta da BIA. Na Consulta, a porta à esquerda do terminal volta à Área de Estudos, e a da direita leva ao Acervo Geral.
- O Acervo Geral abriga estantes numeradas e um canto de leitura. Sua porta volta à Sala de Consulta.
- O Banheiro é uma área de serviço do térreo. A porta com o pictograma fica no fundo à direita, perto das mesas de estudos.
- As portas desses espaços funcionam com E. Os pontos de interesse descrevem o ambiente. As áreas sólidas dos móveis ficam em prefabs de cenário separados dos fundos, em Assets/Prefabs/Cenario.
- Os fundos com iluminação de emergência ficam em Assets/Sprites com o sufixo _Apagao.

A revelação sobre a saída e o Arquivo Zero foi reservada para a continuação. O storyboard é uma referência visual; o GDD atual orienta os fatos da história, inclusive a presença da equipe de segurança no desfecho.

## Como editar e integrar

Edite as falas em Assets/Resources/Dialogos/roteiro.json, mantendo os identificadores id. Cada fala aceita personagem, texto e pensamento. O texto é simples, sem marcação de formatação. O roteiro abaixo registra as falas da entrega original. O JSON é a referência para as revisões e falas das novas salas.

Nas cenas, DialogosDaCena contém o sistema e os pontos de interesse. Cada InteracaoNarrativa permite ajustar a posição, o alcance, o rótulo e o identificador da conversa pelo Inspector. Os pontos usam proximidade, aproveitando os objetos desenhados nos fundos. O terminal da BIA fica na bancada de telas azuis, aproximando-se pela direita da porta de retorno.

Em SistemaDialogo, Caracteres Por Segundo ajusta a velocidade do texto. Zero mostra a fala completa. AberturaBiblioteca expõe a pose dormindo e as posições sentado e em pé. A pose de costas está em Assets/Sprites/Personagem/PauloDormindoCostas.png.

EstadoNarrativo.DefinirFragmentos(quantidade) fica disponível à integração dos enigmas. EstadoNarrativo.NovaPartida() limpa o progresso da tentativa.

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
