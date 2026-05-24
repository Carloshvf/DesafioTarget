// Questão 2:

// a) Números ímpares
    Console.WriteLine("a) Próximo número ímpar:");
    int[] seqA = { 1, 3, 5, 7 };
    int nextA = seqA[^1] + 2;
    Console.WriteLine($"{string.Join(", ", seqA)}, {nextA}\n");

// b) Potências de 2
    Console.WriteLine("b) Próxima potência de 2:");
    int[] seqB = { 2, 4, 8, 16, 32, 64 };
    int nextB = seqB[^1] * 2;
    Console.WriteLine($"{string.Join(", ", seqB)}, {nextB}\n");
    
// c) Quadrados perfeitos
    Console.WriteLine("c) Próximo quadrado perfeito:");
    int[] seqC = { 0, 1, 4, 9, 16, 25, 36 };
    int nC = (int)Math.Sqrt(seqC[^1]) + 1;
    int nextC = nC * nC;
    Console.WriteLine($"{string.Join(", ", seqC)}, {nextC}\n");

// d) Quadrados de números pares
    Console.WriteLine("d) Próximo quadrado de número par:");
    int[] seqD = { 4, 16, 36, 64 };
    int nD = (int)Math.Sqrt(seqD[^1]) + 2;
    int nextD = nD * nD;
    Console.WriteLine($"{string.Join(", ", seqD)}, {nextD}\n");

// e) Fibonacci
    Console.WriteLine("e) Próximo número de Fibonacci:");
    int[] seqE = { 1, 1, 2, 3, 5, 8 };
    int nextE = seqE[^1] + seqE[^2];
    Console.WriteLine($"{string.Join(", ", seqE)}, {nextE}\n");

// f) Números cujo nome começa com a letra 'D'
    Console.WriteLine("f) Próximo número cujo nome começa com 'D' em português:");
    int[] seqF = { 2, 10, 12, 16, 17, 18, 19 };
    int nextF = ProximoNumeroD(seqF[^1]);
    Console.WriteLine($" {string.Join(", ", seqF)}, {nextF}\n");

static string NumeroParaString(int n) => n switch
{
    1 => "um", 2 => "dois", 3 => "três",
    4 => "quatro", 5 => "cinco", 6 => "seis",
    7 => "sete", 8 => "oito", 9 => "nove",
    10 => "dez", 11 => "onze", 12 => "doze",
    13 => "treze", 14 => "catorze", 15 => "quinze",
    16 => "dezesseis", 17 => "dezessete", 18 => "dezoito",
    19 => "dezenove",
    _ when n >= 200 && n < 300 => "duzentos",
    _ => ""
};

static bool ComeçaComD(int n) =>
    NumeroParaString(n).StartsWith('d');

static int ProximoNumeroD(int current)
{
    int candidato = current + 1;
    while (!ComeçaComD(candidato))
        candidato++;
    return candidato;
}