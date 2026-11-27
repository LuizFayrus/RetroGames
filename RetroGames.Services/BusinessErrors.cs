using System.Net;

namespace RetroGames.Services;

public record BusinessError(int Codigo, string Mensagem, HttpStatusCode Status);

public static class BusinessErrors
{
    public static readonly BusinessError PLATAFORMA_NAO_ENCONTRADA =
        new(100, "Plataforma não encontrada.", HttpStatusCode.NotFound);

    public static readonly BusinessError PLATAFORMA_NOME_DUPLICADO =
        new(101, "Já existe uma plataforma cadastrada com este nome.", HttpStatusCode.Conflict);

    public static readonly BusinessError PLATAFORMA_POSSUI_JOGOS =
        new(102, "Não é possível excluir uma plataforma que possui jogos vinculados.", HttpStatusCode.Conflict);

    public static readonly BusinessError JOGO_NAO_ENCONTRADO =
        new(103, "Jogo não encontrado.", HttpStatusCode.NotFound);

    public static readonly BusinessError CONDICAO_NAO_ENCONTRADA =
        new(104, "Condição do jogo não encontrada.", HttpStatusCode.NotFound);

    public static readonly BusinessError GENERO_NAO_ENCONTRADO =
        new(105, "Gênero não encontrado.", HttpStatusCode.NotFound);

    public static readonly BusinessError JOGO_NOME_DUPLICADO =
        new(114, "Já existe um jogo com este nome nesta plataforma.", HttpStatusCode.Conflict);

    public static readonly BusinessError EMAIL_JA_CADASTRADO =
        new(106, "Já existe uma conta com este e-mail.", HttpStatusCode.Conflict);

    public static readonly BusinessError PEDIDO_NAO_ENCONTRADO =
        new(109, "Pedido não encontrado.", HttpStatusCode.NotFound);

    public static readonly BusinessError JOGO_INDISPONIVEL =
        new(110, "Um ou mais jogos não estão disponíveis para venda.", HttpStatusCode.BadRequest);

    public static readonly BusinessError ESTOQUE_INSUFICIENTE =
        new(111, "Estoque insuficiente.", HttpStatusCode.Conflict);

    public static readonly BusinessError PEDIDO_INVALIDO =
        new(3, "O pedido deve conter ao menos um jogo e quantidades entre 1 e 10.", HttpStatusCode.BadRequest);

    public static readonly BusinessError NAO_AUTENTICADO =
        new(4, "É necessário fazer login para acessar este recurso.", HttpStatusCode.Unauthorized);
}