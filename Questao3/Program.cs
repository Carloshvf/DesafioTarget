// Questão 3:

double[] faturamento = {
    0, 0, 1200.50, 3400.00, 2800.75, 0, 0, // semana 1
    4500.00, 1800.25, 0, 2100.00, 3900.50, 0, 0, // semana 2
    2200.00, 5100.75, 3300.00, 1500.50, 4800.25, 0, 0,
    3700.00, 2900.50, 4100.75, 0, 1900.25, 0, 0,
    3100.00, 4400.50, 2600.75, 3800.00, 0, 0, 0,
};

CalcularFaturamento(faturamento);

static void CalcularFaturamento(double[] faturamento)
{
    double menorValor = double.MaxValue;
    double maiorValor = double.MinValue;
    double somaTotal = 0;
    int diasValidos = 0;

    // Mínimo, máximo, soma e contagem
    foreach (double valor in faturamento)
    {
        if (valor == 0) continue; // ignora dias sem faturamento

        if (valor < menorValor) menorValor = valor;
        if (valor > maiorValor) maiorValor = valor;

        somaTotal += valor;
        diasValidos++;
    }

    if (diasValidos == 0)
    {
        Console.WriteLine("Nenhum dia com faturamento encontrado.");
        return;
    }

    double media = somaTotal / diasValidos;

    // Conta dias acima da média
    int diasAcimaMedia = 0;
    foreach (double valor in faturamento)
    {
        if (valor > media) diasAcimaMedia++;
    }

    Console.WriteLine($"Menor faturamento: R$ {menorValor:F2}");
    Console.WriteLine($"Maior faturamento: R$ {maiorValor:F2}");
    Console.WriteLine($"Média anual: R$ {media:F2}");
    Console.WriteLine($"Dias acima da média: {diasAcimaMedia} dias");
}