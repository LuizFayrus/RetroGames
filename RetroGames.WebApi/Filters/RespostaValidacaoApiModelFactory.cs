using System.Text.Json;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Filters;

public static class RespostaValidacaoApiModelFactory
{
    public static RetroGamesResponseApiModel<Dictionary<string, string[]>> Criar(
        IEnumerable<(string Campo, string Mensagem)> erros)
    {
        var errosPorCampo = erros
            .GroupBy(erro => string.IsNullOrWhiteSpace(erro.Campo)
                ? "request"
                : JsonNamingPolicy.CamelCase.ConvertName(
                    erro.Campo[(erro.Campo.LastIndexOf('.') + 1)..]))
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.Select(erro => erro.Mensagem).ToArray());

        return new RetroGamesResponseApiModel<Dictionary<string, string[]>>
        {
            ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO,
            ErrorMessage = ResponseCodes.MENSAGEM_MODEL_STATE_INVALIDO,
            Data = errosPorCampo
        };
    }

    public static RetroGamesResponseApiModel<object> CriarErroSemCampos(int codigo, string mensagem)
    {
        return new RetroGamesResponseApiModel<object>
        {
            ResponseCode = codigo,
            ErrorMessage = mensagem,
            Data = null
        };
    }
}
