# Colónia em Marte — Fundamentos da Programação 2026/2027

**Unidade Curricular:** Fundamentos da Programação  
**Curso:** Licenciatura em Engenharia Informática  
**Docente:** Anastasiya Graça  
**Tecnologia:** C# (.NET 8)

## Grupo

| Nome completo | Número de estudante |
|---------------|--------------------|
| Fábio Alexandre Rómulo Teixeira | 20241821 |
| Marco Estrela Fonseca | 20241582 |
| Carlos Alexandre Avelino Lima | 20240740 |
| Martim Fonseca | 20241218 |


## Estrutura

```
Colonia-de-Marte/
|-- ColoniaEmMarte.csproj          configuração do projeto C#
|-- src/
|   |-- Program.cs                    ponto de entrada: cria o Controller e arranca o programa
|   |-- Models/
|   |   |-- Jogador.cs                historial e estado do jogador no jogo
|   |   |-- Mapa.cs                   grelha 8x8, terrenos e módulos
|   |   |-- Jogo.cs                   estado do jogo e regras
|   |-- Views/
|   |   |-- Vista.cs                  mensagens e escrita no ecrã
|   |-- Controllers/
|   |   |-- JogoController.cs         lê as instruções, valida e liga Model e View
|-- README.md                         relatório
```

## Estratégia de implementação

**Organização em MVC**

O programa está dividido em três partes, cada uma com a sua responsabilidade:

- **Model** (`Models/`): guarda os dados e aplica as regras do jogo. Não escreve
  nada no ecrã.
- **View** (`Views/Vista.cs`): é a única parte que escreve no ecrã. Tem os textos
  exatos das mensagens do enunciado e mostra a listagem (LJ) e o mapa (DJ).
- **Controller** (`Controllers/JogoController.cs`): lê cada linha, verifica os
  erros pela ordem do enunciado, pede ao Model para executar a ação e pede à View
  para mostrar o resultado.

O `Program.cs` só cria o Controller e chama `Executar()`.

Fluxo de uma instrução: `Utilizador -> Controller -> Model -> Controller -> View -> ecrã`

**Tipos de dados criados (Model)**

- `Jogador`: junta num só objeto o nome, o historial (jogos, vitórias, empates,
  derrotas) e o estado no jogo em curso (número da Base, energia, água, metal,
  colonos, construções feitas no turno e se ainda está ativo).
- `Mapa`: guarda três matrizes 8x8:
  - `terreno` (`'P'` Planície, `'G'` Gelo, `'M'` Minério, `'C'` Cratera);
  - `modulo` (`' '` vazio, `'B'` Base, `'S'`, `'X'`, `'H'`);
  - `dono` (número da Base do jogador, ou 0).

  As Bases não atribuídas ficam como Planície, por isso podem ser ocupadas.

- `Jogo`: guarda os jogadores registados num array `Jogador[]` com um contador.
  Quando o array enche, é criado outro com o dobro do tamanho e os jogadores são
  copiados. Guarda também o jogo em curso: `participantes` (pela ordem de jogo),
  `vez` (índice do jogador da vez), `Ronda` e `Mapa`. Tem os métodos das regras:
  construir, demolir, trocar, produzir, passar a vez, desistir e terminar.

**Controller**

- Cada linha é dividida com `Split` e um `switch` escolhe a instrução. Se o número
  de argumentos estiver errado, aparece `Instrução inválida.`
- Cada instrução tem o seu método e verifica os erros pela ordem numerada do
  enunciado. Os erros E1, E2 e E3 estão num só método (`ErroDeTurno`).
- Coordenadas: `"C2"` é convertido em linha `1` e coluna `2` da matriz.

**Regras principais**

- **Ligação ao construir:** o espaço tem de tocar (cima, baixo, esquerda ou direita)
  num espaço do próprio jogador.
- **Ligação ao demolir:** o módulo é retirado e verifica-se se todos os módulos
  continuam a chegar à Base. Parte-se da Base e marcam-se os módulos vizinhos de
  espaços já marcados, até não haver mais alterações. Se sobrar algum módulo por
  marcar, a demolição é cancelada e o módulo volta ao sítio.
- **Produção (TT):** a Base dá 1 de cada recurso, cada Painel dá 2 energia (1 nas
  rondas múltiplas de 4), cada Extrator dá 2 água (Gelo) ou 2 metal (Minério).
  Depois, cada Habitat consome 1 energia e 1 água se houver ambos e dá 1 colono.
- **Vez e rondas:** a vez passa ao próximo jogador ativo. Quando volta ao início
  da ordem, a ronda aumenta.
- **Fim do jogo:** com 15 colonos no TT, quando resta 1 jogador ativo (DS) ou com
  TJ. O historial de todos os participantes é atualizado, incluindo desistentes.
- **LJ:** os jogadores são ordenados com *bubble sort* (vitórias decrescentes e,
  em caso de empate, nome por ordem alfabética).


## Distribuição de tarefas

| Elemento | Instruções / peso associado | Responsabilidades |
|----------|-----------------------------|-------------------|
| Marco Estrela Fonseca | RJ (1), LJ (1), IJ (1), TJ (2) — 5 pontos | Registo e ordenação dos jogadores, inicialização da partida e decisão do vencedor ou empate. |
| Carlos Alexandre Avelino Lima | DM (3), TR (2) — 5 pontos | Demolição com verificação da conectividade da colónia e trocas de recursos à taxa 3:1. |
| Martim Fonseca | CM (3), DS (1) — 4 pontos | Construção, custos e validações de módulos; desistência e remoção dos módulos do jogador. |
| Fábio Alexandre Rómulo Teixeira | TT (3), DJ (3) — 6 pontos | Produção de recursos, tempestades, abastecimento de habitats e apresentação do mapa e estado do jogo. |

