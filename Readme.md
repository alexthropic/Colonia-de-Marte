# Colónia em Marte — Projeto de Fundamentos da Programação

**Unidade Curricular:** Fundamentos da Programação (2026 / 2027)  
**Curso:** Licenciatura em Engenharia Informática  
**Docente:** Anastasiya Graça  
**Tecnologia:** C# (.NET 8)

---

## 1. Identificação do Grupo de Trabalho

| Número de Estudante | Nome Completo | E-mail Institucional |
| :--- | :--- | :--- |
| `20241821` | `Fábio Alexandre Rómulo Teixeira` | `20241821.iade.pt` |
| `20241582` | `Marco Estrela Fonseca` | `20241582@iade.pt` |
| `20240740` | `Carlos Alexandre Avelino Lima` | `20240740@iade.pt` |
| `20241218` | `Martim Fonseca` | `20241218@iade.pt` |

---

## 2. Visão Geral da Solução

O projeto **Colónia em Marte** consiste num jogo de estratégia por turnos para a consola em C#, no qual 2 a 4 agências espaciais disputam a colonização de Marte num mapa simétrico de 8x8. 

A aplicação foi desenvolvida sob o paradigma da programação orientada a objetos com uma **arquitetura em camadas baseada no padrão MVC (Model-View-Controller) suportada por uma camada de Serviços**. O comportamento é estritamente determinista, sem recurso a dependências externas ao .NET 8.

---

## 3. Arquitetura do Software e Estrutura de Ficheiros

Para assegurar uma elevada coesão e um baixo acoplamento, a solução no diretório `src/` está estruturada nas seguintes camadas:

```text
projeto/
│
├── README.md                                  <-- Relatório do projeto
├── ColoniaEmMarte.csproj                      <-- Ficheiro de projeto (.NET 8)
│
└── src/
    ├── Program.cs                             <-- Ponto de entrada (ciclo principal de leitura de comandos)
    │
    ├── Comum/                                 <-- Elementos transversais e constantes
    │   ├── Mensagens.cs                       <-- Constantes com textos exatos de sucesso e insucesso
    │   └── Coordenada.cs                      <-- Conversão e validação de "A1"-"H8" e cálculo de adjacências
    │
    ├── Modelos/ (Models)                      <-- Entidades de dados
    │   ├── Enumerados.cs                      <-- Tipos de Módulo e Recurso
    │   ├── Jogador.cs                         <-- Entidade persistente do jogador (histórico de jogos)
    │   ├── EstadoJogador.cs                   <-- Estado em jogo: recursos (E, A, M), base e colonos
    │   ├── EstadoJogo.cs                      <-- Jogo em curso: mapa, jogadores por ordem, ronda e vez
    │   ├── MapaMarte.cs                       <-- Mapa 8x8, terrenos e posições das Bases
    │   └── Celula.cs                          <-- Representação do espaço da grelha marciana
    │
    ├── Servicos/ (Services)                   <-- Camada com regras de negócio e algoritmos
<<<<<<< HEAD
    │   ├── ServicoJogo.cs                     <-- Ciclo do jogo: rondas, turnos, desistências e fim de jogo
    │   ├── ServicoConectividade.cs            <-- Verificação da conectividade da colónia
    │   ├── ServicoAcoes.cs                    <-- Validação de regras de CM, DM e trocas TR
=======
    │   ├── ServicoAcoes.cs                    <-- Regras de CM e DS e validação E1/E2/E3 (também para DM e TR)
    │   ├── ServicoConectividade.cs            <-- Verificação da conectividade da colónia
>>>>>>> origin/develop
    │   └── ServicoProducao.cs                 <-- Recolha de recursos, tempestades e abastecimento de habitats (TT)
    │
    ├── Controladores/ (Controllers)           <-- Orquestração entre entrada, serviços e vistas
    │   ├── ControladorJogador.cs              <-- Trata as instruções RJ, LJ, IJ e TJ
    │   └── ControladorAcoes.cs                <-- Trata as instruções CM, DS, DM, TR, TT e DJ
    │
    └── Vistas/ (Views)                        <-- Apresentação e formatação das saídas
        └── VistaTabuleiro.cs                  <-- Desenho da matriz 8x8 e resumo no formato do comando DJ
```

### Papel de Cada Camada:
1. **Modelos:** Armazenam o estado do domínio sem dependências externas.
<<<<<<< HEAD
2. **Repositórios:** Gerem o ciclo de vida dos dados em memória (por exemplo, guardar a lista de jogadores registados entre partidas).
3. **Serviços:** Contêm todas as regras do jogo e as validações necessárias (ex: verificar que uma demolição não deixa módulos isolados).
4. **Controladores:** Recebem os argumentos inseridos na consola, acionam as operações nos Serviços e solicitam à Vista a apresentação do resultado.
5. **Vistas:** Garantem que cada linha de texto emitida para a consola corresponde rigorosamente ao formato exigido no enunciado.
=======
2. **Serviços:** Contêm todas as regras do jogo e as validações necessárias (ex: verificar que uma demolição não deixa módulos isolados).
3. **Controladores:** Recebem os argumentos inseridos na consola, acionam as operações nos Serviços e solicitam à Vista a apresentação do resultado.
4. **Vistas:** Garantem que cada linha de texto emitida para a consola corresponde rigorosamente ao formato exigido no enunciado.
>>>>>>> origin/develop

---

## 4. Distribuição Equilibrada de Tarefas

A carga de trabalho foi distribuída de forma rigorosa tendo em conta a ponderação oficial das instruções na avaliação quantitativa (total de 20 pontos), garantindo cerca de 5 pontos de responsabilidade direta e uma camada arquitetural a cada elemento:

### Aluno 1 (`Marco Fonseca`) — 5 Pontos de Avaliação
* **Camadas:** `Modelos/Jogador.cs`, `Controladores/ControladorJogador.cs`, `Program.cs`.
* **Instruções:** `RJ` (1 pt), `LJ` (1 pt), `IJ` (1 pt) e `TJ` (2 pts).
* **Responsabilidades:** Ciclo de vida da aplicação, registo e ordenação de jogadores (por vitórias e ordem alfabética), inicialização da partida e cálculo do vencedor/empate.

### Aluno 2 (`Carlos Lima`) — 5 Pontos de Avaliação
* **Camadas:** `Comum/Coordenada.cs`, `Modelos/Celula.cs`, `Modelos/MapaMarte.cs`, `Servicos/ServicoConectividade.cs`.
* **Instruções:** `DM` (3 pts) e `TR` (2 pts).
* **Responsabilidades:** Gestão espacial do tabuleiro 8x8, trocas de recursos à taxa 3:1, execução da demolição de módulos para validação da conectividade da colónia.

### Aluno 3 (`Martim Fonseca`) — 4 Pontos de Avaliação (Alta Complexidade)
* **Camadas:** `Modelos/EstadoJogador.cs`, `Servicos/ServicoAcoes.cs`, `Controladores/ControladorAcoes.cs`.
* **Instruções:** `CM` (3 pts) e `DS` (1 pt).
* **Responsabilidades:** Implementação da lógica de custos e validação exaustiva dos 10 cenários de insucesso na construção de módulos (`CM`), bem como a lógica de desistência (`DS`) e limpeza de módulos do mapa.

### Aluno 4 (`Fabio Romulo`) — 6 Pontos de Avaliação
* **Camadas:** `Servicos/ServicoProducao.cs`, `Vistas/VistaTabuleiro.cs`, `Comum/Mensagens.cs`.
* **Instruções:** `TT` (3 pts) e `DJ` (3 pts).
* **Responsabilidades:** Ciclo de produção ao terminar turno (recolha com penalização de tempestades e abastecimento sequencial de habitats), renderização completa da grelha marciana e elaboração da suite de testes automáticos.

---

## 5. Decisões de Implementação e Algoritmos

1. **Precedência na Validação de Erros:**  
   Em conformidade com o enunciado, quando ocorrem múltiplos erros em simultâneo, o sistema reporta unicamente o primeiro erro segundo a ordem numérica indicada. Esta regra foi implementada através de validações encadeadas nos Serviços.
2. **Ordem de Leitura no Abastecimento de Habitats:**  
   Durante a produção (`TT`), os habitats ativos do jogador são ordenados de cima para baixo e da esquerda para a direita (`A1` a `H8`). Caso o jogador não disponha de 1 Energia e 1 Água para todos os seus habitats, apenas os primeiros na ordem de leitura são abastecidos e acolhem colonos; os restantes ficam inativos.
3. **Terminação Segura da Aplicação:**  
   O ciclo de entrada em `Program.cs` interrompe a execução de forma limpa assim que deteta uma linha nula, vazia ou composta exclusivamente por caracteres de espaçamento.

---

## 6. Instruções do Jogo (Jogadas)

O jogo lê **uma instrução por linha**. Cada linha começa pelo código da instrução (2 letras), seguido dos respetivos argumentos separados por espaços. Uma **linha vazia** termina a aplicação.

Cada instrução abaixo corresponde a um método no código: as de jogador em `ControladorJogador` (RJ, LJ, IJ, TJ) e as ações em `ControladorAcoes` (CM, DS, DM, TR, TT, DJ), encaminhadas pelo ciclo principal de [Program.cs](file:///c:/Users/alexr/Desktop/Colonia-de-Marte/src/Program.cs).

### 6.1 Ciclo de uma partida

1. Registar 2 a 4 jogadores com `RJ`.
2. Iniciar a partida com `IJ Nome1 Nome2 [Nome3] [Nome4]`.
3. Em cada turno, o jogador da vez pode construir (`CM`), demolir (`DM`) e/ou trocar recursos (`TR`).
4. Terminar o turno com `TT Nome` — faz a produção e passa a vez ao jogador seguinte.
5. Vence o primeiro jogador a atingir **15 colonos**. A partida também pode terminar com `TJ` (mais colonos) ou por desistências (`DS`).
6. `DJ` mostra o tabuleiro a qualquer momento.

### 6.2 Referência das instruções

| Instrução | Sintaxe | O que faz |
| :--- | :--- | :--- |
| **RJ** | `RJ Nome` | Regista um novo jogador. Resposta: `Jogador registado com sucesso.` (ou `Jogador existente.`). |
| **LJ** | `LJ` | Lista os jogadores por vitórias e, em empate, por ordem alfabética: `Nome Jogos Vitórias Empates Derrotas`. |
| **IJ** | `IJ Nome1 Nome2 [Nome3] [Nome4]` | Inicia o jogo com 2 a 4 jogadores registados, atribuindo as Bases pela ordem indicada. |
| **TJ** | `TJ` | Termina o jogo em curso; vence o jogador ativo com mais colonos (empate se houver mais do que um). |
| **CM** | `CM Nome Tipo Coordenada` | Constrói um módulo (`S`, `X` ou `H`) na coordenada, ex.: `CM Ana S C2`. |
| **DM** | `DM Nome Coordenada` | Demole um módulo do próprio jogador e recupera `+1 metal`. |
| **TR** | `TR Nome RecursoEntregue RecursoRecebido` | Troca **3 unidades** de um recurso por **1** de outro, ex.: `TR Ana M E`. |
| **TT** | `TT Nome` | Termina o turno: recolhe recursos, abastece habitats e passa a vez. |
| **DS** | `DS Nome` | O jogador desiste; os seus módulos e Base são retirados do mapa. |
| **DJ** | `DJ` | Desenha o tabuleiro 8x8 e um resumo de recursos/colonos por jogador. |

### 6.3 Módulos, terrenos e custos (CM)

| Tipo | Letra | Terreno | Custo |
| :--- | :---: | :--- | :--- |
| Painel solar | `S` | Planície | 2 metal |
| Extrator | `X` | Gelo ou Minério | 2 metal + 1 energia |
| Habitat | `H` | Planície | 3 metal + 1 energia |

Regras do `CM`:
* Máximo de **2 construções por turno**.
* O espaço tem de estar livre e tocar (sem diagonais) na Base ou num módulo do próprio jogador.
* Erros verificados por esta ordem: jogo em curso → jogador participante → é a vez → tipo inexistente → coordenada inválida → limite de construções → espaço ocupado → terreno incompatível → espaço não ligado → recursos insuficientes.

### 6.4 Recursos, produção e vitória (TT)

* Recursos representados por `E` (Energia), `A` (Água) e `M` (Metal).
* Cada jogador começa com **3 energia, 2 água e 6 metal**.
* Produção no fim do turno (`TT`):
  * **Base:** +1 energia, +1 água, +1 metal.
  * **Painel solar (`S`):** +2 energia (+1 em ronda de tempestade).
  * **Extrator (`X`):** +2 água em Gelo ou +2 metal em Minério.
  * **Habitat (`H`):** consome 1 energia + 1 água e acolhe 1 colono, pela ordem de leitura (`A1` → `H8`).
* As rondas múltiplas de 4 são de **tempestade** (os painéis solares produzem metade).
* Vence o primeiro jogador a atingir **15 colonos**.

### 6.5 Bases e coordenadas

* As coordenadas vão de `A1` a `H8` (colunas `A`-`H`, linhas `1`-`8`).
* As Bases são fixas, conforme a ordem no `IJ`:

| Jogador | Base | Coordenada |
| :---: | :--- | :---: |
| 1.º | Base 1 | `B2` |
| 2.º | Base 2 | `G7` |
| 3.º | Base 3 | `G2` |
| 4.º | Base 4 | `B7` |

### 6.6 Exemplo de partida

```text
RJ Ana
Jogador registado com sucesso.
RJ Bruno
Jogador registado com sucesso.
IJ Ana Bruno
Jogo iniciado com sucesso.
CM Ana S C2
Módulo construído.
TR Ana M E
Troca efetuada.
TT Ana
Turno terminado. Produção: E+3 A+1 M+1. Habitats ativos: 0 de 0. Novo turno do jogador Bruno.
DJ
(tabuleiro 8x8 com recursos e colonos de cada jogador)
TJ
Jogo terminado. Empate: Ana, Bruno.
```

---

## 7. Como Compilar e Executar

### Pré-requisitos:
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

### Compilação:
```bash
dotnet build
```

### Execução:
```bash
dotnet run
```

### Validação com Ficheiro de Teste (Redirecionamento de Input):
```bash
dotnet run < input.txt
```
