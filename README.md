# Projeto-Sistema-de-Processamento-de-Logs-de-Alta-Performance-Zero-Allocation-
# Projeto: Sistema de Processamento de Logs de Alta Performance (Zero Allocation)

## 1. Cenário

Um serviço de ingestão precisa processar aproximadamente 1 milhão de linhas de logs por minuto, recebendo registros estruturados no seguinte formato:

`[TIMESTAMP]|LEVEL|THREAD_ID|CORRELATION_ID|MESSAGE`

Exemplo:

`2026-12-03 08:15:42|ERROR|5821|REQ-A72F91|Falha ao processar pagamento do cliente`

Uma abordagem tradicional utilizando `string.Split('|')` e `Substring()` gera múltiplas alocações de strings na Heap. Em cenários de alto volume, essas alocações aumentam a pressão sobre o Garbage Collector (GC), especialmente nas gerações Gen 0 e Gen 1, podendo provocar pausas e reduzir o desempenho da aplicação.

## 2. Objetivo

Desenvolver um parser de logs de alta performance utilizando `ReadOnlySpan<char>`, capaz de receber uma linha de log e extrair seus cinco campos sem realizar alocações de novas strings na Heap.

O objetivo é reduzir o consumo de memória, minimizar a atuação do Garbage Collector e melhorar a velocidade de processamento.

## 3. Requisitos técnicos

O sistema deverá:

- Receber uma linha de log utilizando `ReadOnlySpan<char>`.
- Extrair os cinco campos do registro sem criar novas strings.
- Utilizar `MemoryExtensions.Split()` ou controle manual de índices com `IndexOf()` sobre `ReadOnlySpan<char>`.
- Utilizar `Range` para delimitar os campos.
- Converter os campos numéricos utilizando `int.TryParse()` baseado em Span.
- Converter datas utilizando `DateTime.TryParse()` baseado em Span.
- Evitar alocações desnecessárias na Heap durante o processamento.
- Garantir que os dois métodos produzam resultados equivalentes.

## 4. Implementações

O projeto deverá possuir duas implementações independentes:

### Implementação 1 — Parser tradicional

Utilizar:
- `string.Split('|')`;
- `Substring()`, quando necessário;
- `int.Parse()`;
- `DateTime.Parse()`.

### Implementação 2 — Parser otimizado

Utilizar:
- `ReadOnlySpan<char>`;
- `MemoryExtensions.Split()` ou `IndexOf()`;
- `Range`;
- `int.TryParse()`;
- `DateTime.TryParse()`.

## 5. Benchmark comparativo

Criar um benchmark utilizando BenchmarkDotNet para comparar as duas implementações sob as mesmas condições.

Utilizar `[MemoryDiagnoser]` para analisar as alocações de memória.

O benchmark deverá avaliar:

- Mean: tempo médio de execução.
- Allocated: quantidade de memória alocada.
- Gen 0: frequência de coleta da geração 0.
- Gen 1: frequência de coleta da geração 1.
- Ratio: comparação de desempenho entre os métodos.

## 6. Critérios de aceitação

O projeto deverá atender aos seguintes critérios:

1. O método baseado em `ReadOnlySpan<char>` deverá apresentar exatamente 0 bytes alocados (0 B) no benchmark.
2. O método otimizado deverá ser pelo menos 3 vezes mais rápido que a implementação tradicional.
3. Ambos os métodos deverão processar os mesmos registros.
4. Ambos deverão extrair e interpretar corretamente os cinco campos.
5. As condições de benchmark deverão ser equivalentes.
6. Os resultados deverão ser comprovados por meio do BenchmarkDotNet.

## 7. Resultado esperado

Entregar um parser de logs otimizado, acompanhado de um benchmark comparativo que demonstre quantitativamente as diferenças entre a abordagem tradicional e a abordagem baseada em `ReadOnlySpan<char>`.

O projeto deverá demonstrar conhecimentos sobre gerenciamento de memória em C#, Stack, Managed Heap, Garbage Collector, Span, ReadOnlySpan, Range, IndexOf, TryParse e BenchmarkDotNet.

## 8. Definição de conclusão

O projeto será considerado concluído quando as duas implementações estiverem funcionais, produzirem resultados equivalentes e o BenchmarkDotNet comprovar se os critérios de zero alocação e ganho mínimo de desempenho foram atingidos.

Observação: `TryParse` será utilizado para converter os campos. `TryFormat` poderá ser utilizado caso seja necessário formatar valores sem criar novas strings. As metas de desempenho são critérios experimentais e deverão ser validadas nas medições.