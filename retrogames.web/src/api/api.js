import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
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
