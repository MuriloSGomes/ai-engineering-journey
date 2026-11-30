-- Executado só na primeira subida do container (volume vazio)
CREATE EXTENSION IF NOT EXISTS vector;

-- Tabela de teste: 768 dimensões = tamanho do nomic-embed-text
CREATE TABLE IF NOT EXISTS smoke_test (
    id        serial PRIMARY KEY,
    conteudo  text NOT NULL,
    embedding vector(768)
);
