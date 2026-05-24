# Desafio Técnico — Target Sistemas

Resolução do desafio técnico para a vaga na **Target Sistemas**, desenvolvido em **C#/.NET** e **SQL**.

---

## Tecnologias Utilizadas

- C# / .NET 9
- SQLite
- brModelo (modelagem de banco de dados)

---

## Estrutura do Projeto

```
DesafioTarget/
├── Questao1/          # Análise de trecho de código
├── Questao2/          # Lógica de sequências numéricas
├── Questao3/          # Cálculo de faturamento anual
├── Questao4/          # Modelagem de banco de dados
│   ├── Conceitual_Target.brM3
│   ├── Conceitual_Target.png
│   ├── Logico_Target.brM3
│   ├── Logico_Target.png
│   └── script.sql
└── Questao5/          # Problema de velocidade e cruzamento
```

---

## Questões

### Questão 1 — Análise de Código
Dado o trecho de código abaixo, determinar o valor final da variável `SOMA`:

```
int INDICE = 12, SOMA = 0, K = 1;
enquanto K < INDICE faça
{ K = K + 1; SOMA = SOMA + K; }
imprimir(SOMA);
```

**Resultado:** `SOMA = 77`

O loop incrementa `K` antes de somá-lo, portanto soma os valores de 2 a 12: `2 + 3 + 4 + ... + 12 = 77`.

---

### Questão 2 — Lógica de Sequências
Identificar o padrão e completar o próximo elemento de cada sequência:

| Sequência | Padrão | Próximo |
|-----------|--------|---------|
| 1, 3, 5, 7, ___ | Números ímpares (+2) | **9** |
| 2, 4, 8, 16, 32, 64, ___ | Potências de 2 (×2) | **128** |
| 0, 1, 4, 9, 16, 25, 36, ___ | Quadrados perfeitos (n²) | **49** |
| 4, 16, 36, 64, ___ | Quadrados de números pares ((2n)²) | **100** |
| 1, 1, 2, 3, 5, 8, ___ | Fibonacci (F(n-1) + F(n-2)) | **13** |
| 2, 10, 12, 16, 17, 18, 19, ___ | Números cujo nome em português começa com "D" | **200** |

---

### Questão 3 — Faturamento Anual
Dado um vetor com o faturamento diário de uma distribuidora, o programa calcula:
- Menor valor de faturamento do ano
- Maior valor de faturamento do ano
- Número de dias com faturamento acima da média anual

Dias sem faturamento (finais de semana e feriados) são ignorados nos cálculos. O algoritmo realiza o processamento em **O(n)**, percorrendo o vetor apenas duas vezes.

---

### Questão 4 — Banco de Dados
Modelagem de um cadastro de clientes com as seguintes regras de negócio:
- Um cliente pode ter número ilimitado de telefones
- Cada telefone possui um tipo (comercial, celular, etc.)
- Cada cliente está associado a um estado brasileiro

#### Modelo Conceitual
![Modelo Conceitual](Questao4/Conceitual_Target.png)

#### Modelo Lógico
![Modelo Lógico](Questao4/Logico_Target.png)

#### Busca SQL — Clientes do estado de São Paulo
```sql
SELECT
    c.id_cliente,
    c.razao_social,
    tt.descricao  AS tipo_telefone,
    t.numero      AS telefone
FROM CLIENTE c
INNER JOIN ESTADO        e  ON c.id_estado  = e.id_estado
INNER JOIN TELEFONE      t  ON t.id_cliente = c.id_cliente
INNER JOIN TIPO_TELEFONE tt ON tt.id_tipo   = t.id_tipo
WHERE e.sigla = 'SP'
ORDER BY c.razao_social, tt.descricao;
```

---

### Questão 5 — Cruzamento de Veículos
Um carro parte de Ribeirão Preto a 90 km/h e um caminhão parte de Barretos a 80 km/h, em sentidos opostos, numa rodovia de 125 km.

O carro possui 3 pedágios sem dispositivo de cobrança automática, com 5 minutos de atraso em cada um.

**Conclusão:** No momento do cruzamento, ambos os veículos estão no **mesmo ponto físico** da rodovia, portanto estão igualmente próximos de Ribeirão Preto — a **46,18 km** da cidade.

| | Sem pedágio | Com pedágio |
|---|---|---|
| Tempo até cruzamento | 44,12 min | — |
| Atraso do carro | — | 15 min |
| Avanço extra do caminhão | — | 20,00 km |
| Ponto de cruzamento | 66,18 km de RP | **46,18 km de RP** |

---

## Como Executar

### Pré-requisitos
- [.NET 9 SDK](https://dotnet.microsoft.com/download)

### Rodando cada questão

```bash
# Questão 1
dotnet run --project Questao1/Questao1.csproj

# Questão 2
dotnet run --project Questao2/Questao2.csproj

# Questão 3
dotnet run --project Questao3/Questao3.csproj

# Questão 5
dotnet run --project Questao5/Questao5.csproj
```

### Questão 4 — SQL

Para executar o script SQL com SQLite:

```bash
sqlite3 target.db < Questao4/script.sql
```
