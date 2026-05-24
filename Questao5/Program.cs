// Questão 5:

double distanciaTotal = 125.0;
double velocidadeCarro = 90.0;
double velocidadeCaminhao = 80.0;
int pedagios = 3;
double atrasoPorPedagio = 5.0;  

// Tempo de atraso total do carro em horas
double atrasoHoras = (pedagios * atrasoPorPedagio) / 60.0;

// Tempo até cruzamento sem pedágio
double tempoCruzamento = distanciaTotal / (velocidadeCarro + velocidadeCaminhao);

// Durante o atraso do carro, o caminhão continua andando
double avancoCaminhaoNoAtraso = velocidadeCaminhao * atrasoHoras;

// Ponto de cruzamento real a partir de Ribeirão Preto
double posicaoSemPedagio = velocidadeCarro * tempoCruzamento;
double posicaoComPedagio = posicaoSemPedagio - avancoCaminhaoNoAtraso;

// Distância de cada um até Ribeirão Preto no cruzamento real
double distCarroAteRP = posicaoComPedagio;
double distCaminhaoAteRP = posicaoComPedagio;

Console.WriteLine("=== Cruzamento sem pedágio ===");
Console.WriteLine($"Tempo até cruzamento: {tempoCruzamento * 60:F2} minutos");
Console.WriteLine($"Posição do cruzamento: {posicaoSemPedagio:F2} km de Ribeirão Preto");

Console.WriteLine("\n=== Impacto dos pedágios ===");
Console.WriteLine($"Atraso total do carro: {pedagios * atrasoPorPedagio} minutos");
Console.WriteLine($"Avanço extra do caminhão: {avancoCaminhaoNoAtraso:F2} km");

Console.WriteLine("\n=== Cruzamento real (com pedágio) ===");
Console.WriteLine($"Posição do cruzamento: {posicaoComPedagio:F2} km de Ribeirão Preto");
Console.WriteLine($"\nAmbos se encontram a {posicaoComPedagio:F2} km de Ribeirão Preto");
Console.WriteLine("Estão igualmente próximos pois estão no mesmo ponto.");