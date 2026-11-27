USE db2025108032;

CREATE TABLE tb_situacao_pedido (
    co_situacao_pedido INT NOT NULL,
    ds_situacao_pedido VARCHAR(50) NOT NULL,
    CONSTRAINT pk_tb_situacao_pedido PRIMARY KEY (co_situacao_pedido),
    CONSTRAINT uq_tb_situacao_pedido_ds UNIQUE (ds_situacao_pedido)
);

CREATE TABLE tb_pedido (
    co_seq_pedido INT AUTO_INCREMENT NOT NULL,
    dt_pedido DATETIME NOT NULL,
    vl_total DECIMAL(10,2) NOT NULL,
    co_usuario INT NOT NULL,
    co_situacao_pedido INT NOT NULL,
    CONSTRAINT pk_tb_pedido PRIMARY KEY (co_seq_pedido),
    CONSTRAINT fk_tb_pedido_usuario FOREIGN KEY (co_usuario) REFERENCES tb_usuario (co_seq_usuario),
    CONSTRAINT fk_tb_pedido_situacao FOREIGN KEY (co_situacao_pedido) REFERENCES tb_situacao_pedido (co_situacao_pedido)
);

CREATE TABLE tb_item_pedido (
    co_seq_item_pedido INT AUTO_INCREMENT NOT NULL,
    qt_item INT NOT NULL,
    vl_unitario DECIMAL(10,2) NOT NULL,
    co_pedido INT NOT NULL,
    co_jogo INT NOT NULL,
    CONSTRAINT pk_tb_item_pedido PRIMARY KEY (co_seq_item_pedido),
    CONSTRAINT uq_tb_item_pedido_pedido_jogo UNIQUE (co_pedido, co_jogo),
    CONSTRAINT fk_tb_item_pedido_pedido FOREIGN KEY (co_pedido) REFERENCES tb_pedido (co_seq_pedido),
    CONSTRAINT fk_tb_item_pedido_jogo FOREIGN KEY (co_jogo) REFERENCES tb_jogo (co_seq_jogo)
);

INSERT INTO tb_situacao_pedido (co_situacao_pedido, ds_situacao_pedido) VALUES
(1, 'Pendente'),
(2, 'Pago'),
(3, 'Enviado'),
(4, 'Cancelado');
