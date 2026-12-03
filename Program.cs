
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

[MemoryDiagnoser]
public class ParseLog
{
    private readonly string log =
        "2026-12-03 08:15:42|ERROR|5821|REQ-A72F91|Falha ao processar pagamento do cliente";

    [Benchmark(Baseline = true)]
    // abordagem que gera alocações na memoria e pressiona o gc 
    public int methodWithSplit()
    {
        int resultado = 0;

        for (int i = 0; i < 1000000; i++)// simula um processamento 1000000 requisções
        {
            string[] division = log.Split('|'); //  aloca uma nova string na memoria 

            int threadId = int.Parse(division[2]);
            DateTime date = DateTime.Parse(division[0]);

            resultado += threadId;
        }

        return resultado;
    }

    [Benchmark]
    public int methodWithSpan()
    {
        Span<Range> position = stackalloc Range[5]; // se escolher a opção de utilizar o memory.extensions cuidado ao utilizar o stackalloc. Não o coloque dentro de um loop pois isso vai ocaisonar em stackoverflow.

        int resultado = 0;

        for (int i = 0; i < 1000000; i++)
        {
            ReadOnlySpan<char> text = log.AsSpan(); 

            text.Split(position, '|');

            ReadOnlySpan<char> data = text[position[0]];

            if (DateTime.TryParse(data, out DateTime dataResultado))
            {
                ReadOnlySpan<char> dataId = text[position[2]];

                if (int.TryParse(dataId, out int valor))
                {
                    resultado += valor;
                }
            }
        }

        return resultado;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<ParseLog>();
    }
}
