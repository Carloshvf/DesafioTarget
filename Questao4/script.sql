-- Questão 4:

CREATE TABLE ESTADO (
    id_estado INT PRIMARY KEY,
    sigla CHAR(2) NOT NULL UNIQUE,
    nome VARCHAR(50) NOT NULL
);

CREATE TABLE TIPO_TELEFONE (
    id_tipo INT PRIMARY KEY,
    descricao VARCHAR(30) NOT NULL
);

CREATE TABLE CLIENTE (
    id_cliente INT PRIMARY KEY,
    razao_social VARCHAR(100) NOT NULL,
    id_estado INT NOT NULL,
    FOREIGN KEY (id_estado) REFERENCES ESTADO(id_estado)
);

CREATE TABLE TELEFONE (
    id_telefone INT PRIMARY KEY,
    id_cliente INT NOT NULL,
    id_tipo INT NOT NULL,
    numero VARCHAR(20) NOT NULL,
    FOREIGN KEY (id_cliente) REFERENCES CLIENTE(id_cliente),
    FOREIGN KEY (id_tipo) REFERENCES TIPO_TELEFONE(id_tipo)
);

SELECT
    c.id_cliente,
    c.razao_social,
    tt.descricao AS tipo_telefone,
    t.numero AS telefone
FROM CLIENTE c
INNER JOIN ESTADO e ON c.id_estado = e.id_estado
INNER JOIN TELEFONE t ON t.id_cliente = c.id_cliente
INNER JOIN TIPO_TELEFONE tt ON tt.id_tipo = t.id_tipo
WHERE e.sigla = 'SP'
ORDER BY c.razao_social, tt.descricao;