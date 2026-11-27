import api from './api.js'

export const jogoApi = {
  async listar(filtros = {}, config = {}) {
    const resposta = await api.get('/Jogo', { ...config, params: filtros })
    return resposta.data.data
  },

  async buscarPorId(id, config = {}) {
    const resposta = await api.get(`/Jogo/${id}`, config)
    return resposta.data.data
  },
}

export const plataformaApi = {
  async listar(config = {}) {
    const resposta = await api.get('/Plataforma', config)
    return resposta.data.data
  },
}

export const generoApi = {
  async listar(config = {}) {
    const resposta = await api.get('/Genero', config)
    return resposta.data.data
  },
}

export const condicaoJogoApi = {
  async listar(config = {}) {
    const resposta = await api.get('/CondicaoJogo', config)
    return resposta.data.data
  },
}
