import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

let tokenCsrf
let carregamentoTokenCsrf

api.interceptors.request.use(async (config) => {
  const metodo = config.method?.toLowerCase()
  if (!['post', 'put', 'patch', 'delete'].includes(metodo)) return config

  if (!tokenCsrf) {
    carregamentoTokenCsrf ??= api.get('/Autenticacao/csrf')
      .then((resposta) => {
        tokenCsrf = resposta.data.data
        return tokenCsrf
      })
      .finally(() => {
        carregamentoTokenCsrf = undefined
      })
    await carregamentoTokenCsrf
  }

  config.headers.set('X-XSRF-TOKEN', tokenCsrf)
  return config
})

api.interceptors.response.use(
  (resposta) => resposta,
  (erro) => {
    const rota = erro.config?.url ?? ''
    const respostaEsperada =
      rota.endsWith('/Autenticacao/eu') || rota.endsWith('/Autenticacao/login')

    if (erro.response?.status === 401 && !respostaEsperada) {
      window.dispatchEvent(new Event('sessao:expirada'))
    }

    return Promise.reject(erro)
  },
)

export default api
