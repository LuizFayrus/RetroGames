# Desafio de compras — versão básica

Implementação dos requisitos C01–C05 para cadastro de clientes, carrinho, finalização de pedidos e consulta de pedidos.

## Funcionalidades

- Cadastro de cliente por `POST /api/Autenticacao/cadastrar`; cria perfil Cliente ativo, grava somente o hash da senha e inicia a sessão por cookie.
- Carrinho persistido no navegador, com limite de 1 a 10 unidades por jogo. O carrinho não é fonte confiável para preço ou estoque.
- Finalização por `POST /api/Pedido`, exclusiva para clientes autenticados. O Service consulta os preços e o estoque atuais, cria o pedido Pendente e seus itens e debita o estoque dentro da mesma transação.
- Consulta por `GET /api/Pedido/meus`, que retorna apenas os pedidos do cliente autenticado, do mais recente ao mais antigo.
- Proteção CSRF nas requisições que alteram dados. O front-end busca o token em `GET /api/Autenticacao/csrf` e envia o cabeçalho `X-XSRF-TOKEN`.

As respostas da API mantêm o envelope `{ "responseCode", "data", "errorMessage" }`. Os erros do desafio são: 106 (e-mail já cadastrado), 110 (jogo indisponível) e 111 (estoque insuficiente); o código 114 ficou reservado para nome de jogo duplicado.

## Banco de dados

Execute o novo script `database/05_create_purchase_tables.sql` uma única vez, depois dos scripts anteriores. Ele cria as tabelas de situação, pedido e item do pedido e inclui as quatro situações fixas. O script não foi executado automaticamente.

## Verificação

Na raiz do repositório:

```bash
dotnet test RetroGames.WebApi.UnitTests/RetroGames.WebApi.UnitTests.csproj
dotnet build RetroGames.WebApi/RetroGames.WebApi.csproj
```

Na pasta `retrogames.web`:

```bash
npm run lint
npm run build
```

Para testar gravações pelo Swagger, obtenha primeiro `GET /api/Autenticacao/csrf`; envie o `data` retornado no cabeçalho `X-XSRF-TOKEN` nas requisições POST. Use uma conta Cliente para finalizar e consultar pedidos.
