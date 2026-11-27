USE db2025108032;

ALTER TABLE tb_plataforma
    ADD COLUMN no_fabricante VARCHAR(80) NULL,
    ADD COLUMN nu_ano_lancamento INT NULL;

ALTER TABLE tb_jogo
    ADD COLUMN nu_ano_lancamento INT NULL;
