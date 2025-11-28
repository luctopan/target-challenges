# Solução do Desafio Técnico - C# (.NET 10)

Este repositório contém a minha implementação para os desafios propostos, focando na resolução de algoritmos de regras de negócio, manipulação de dados JSON e cálculos financeiros.

A solução foi desenvolvida utilizando **C#** e o framework **.NET 10**, aproveitando os recursos nativos de serialização e manipulação de coleções para garantir performance e clareza no código.

## Visão Geral da Arquitetura

Optei por não concentrar a lógica dentro do ponto de entrada da aplicação (`Program.cs`). Em vez disso, a solução foi modularizada para separar as responsabilidades (Princípio da Responsabilidade Única). Cada desafio possui sua própria classe de serviço e modelos de dados dedicados.

A estrutura do projeto foi organizada da seguinte forma:

* **Camada de Entrada:** O `Program.cs` atua apenas como orquestrador, invocando os métodos de cada módulo.
* **Manipulação de Dados:** Utilizei o `System.Text.Json` (nativo do .NET) para leitura e desserialização dos arquivos, devido à sua alta performance e menor overhead de memória comparado a bibliotecas de terceiros.
* **Lógica de Negócio:** Uso extensivo de **LINQ** para operações de agregação e filtragem, o que tornou o código mais declarativo e fácil de ler.

## Detalhes da Implementação

### 1. Cálculo de Comissões (`DesafioComissoes.cs`)
O objetivo era processar um registro de vendas e calcular o repasse baseado em faixas de valores.
* Implementei a lógica de faixas (0%, 1% e 5%) encapsulada em um método privado para facilitar testes isolados.
* Utilizei `GroupBy` do LINQ para consolidar os valores por vendedor, eliminando a necessidade de laços de repetição manuais e complexos.

### 2. Controle de Estoque (`DesafioEstoque.cs`)
Módulo responsável pela gestão de entradas e saídas de produtos.
* Para atender ao requisito de identificação única da transação, utilizei a geração de GUIDs (`Guid.NewGuid()`), garantindo rastreabilidade.
* O sistema valida a existência do produto antes de efetuar a operação, prevenindo inconsistências na massa de dados.

### 3. Cálculo de Juros (`DesafioJuros.cs`)
Implementação de cálculo financeiro para títulos vencidos.
* A lógica considera a diferença de dias (`TimeSpan`) entre a data de vencimento e a data atual.
* Aplicação de taxa de juros simples de 2,5% ao dia sobre o valor original.

## Pré-requisitos e Execução

Para executar o projeto, é necessário ter o SDK do **.NET 10** instalado no ambiente.

1. Clone o repositório ou extraia os arquivos.
2. Certifique-se de que os arquivos de dados `vendas.json` e `estoque.json` estejam no diretório raiz da execução.
3. Execute o comando abaixo no terminal:

```bash
dotnet run
```

## Estrutura de Arquivos
* Program.cs: Menu principal e execução sequencial dos desafios.

* DesafioComissoes.cs: Lógica de vendas e comissionamento.

* DesafioEstoque.cs: Lógica de movimentação de inventário.

* DesafioJuros.cs: Lógica de juros e datas.

* .json: Arquivos de dados utilizados para leitura.

---
Estou à disposição para detalhar qualquer decisão técnica tomada durante o desenvolvimento desta solução.