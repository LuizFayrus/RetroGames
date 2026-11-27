export function obterMensagemErro(erro) {
  if (!erro?.response) {
    return 'Não foi possível conectar ao servidor.'
  }

  return erro.response.data?.errorMessage
    || 'Não foi possível carregar os dados. Tente novamente.'
}

export function obterErrosDosCampos(erro) {
  const resposta = erro?.response?.data
  if (resposta?.responseCode !== 3 || !resposta.data || typeof resposta.data !== 'object') {
    return {}
  }

  return Object.fromEntries(
    Object.entries(resposta.data).map(([campo, mensagens]) => [
      campo,
      Array.isArray(mensagens) ? mensagens.join(' ') : String(mensagens),
    ]),
  )
}
