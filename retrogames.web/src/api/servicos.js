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

  async inserir(jogo) {
    const resposta = await api.post('/Jogo', jogo)
    return resposta.data.data
  },

  async alterar(id, jogo) {
    const resposta = await api.put(`/Jogo/${id}`, jogo)
    return resposta.data.data
  },

  async desativar(id) {
    const resposta = await api.delete(`/Jogo/${id}`)
    return resposta.data
  },
}

export const plataformaApi = {
  async listar(config = {}) {
    const resposta = await api.get('/Plataforma', config)
    return resposta.data.data
  },

  async inserir(plataforma) {
    const resposta = await api.post('/Plataforma', plataforma)
    return resposta.data.data
  },

  async alterar(id, plataforma) {
    const resposta = await api.put(`/Plataforma/${id}`, plataforma)
    return resposta.data.data
  },

  async excluir(id) {
    const resposta = await api.delete(`/Plataforma/${id}`)
    return resposta.data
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

export const autenticacaoApi = {
  async cadastrar(dados) {
    const resposta = await api.post('/Autenticacao/cadastrar', dados)
    return resposta.data.data
  },

  async entrar(credenciais) {
    const resposta = await api.post('/Autenticacao/login', credenciais)
    return resposta.data.data
  },

  async sair() {
    const resposta = await api.post('/Autenticacao/logout')
    return resposta.data
  },

  async usuarioAtual() {
    const resposta = await api.get('/Autenticacao/eu')
    return resposta.data.data
  },
}

export const pedidoApi = {
  async finalizar(pedido) {
    const resposta = await api.post('/Pedido', pedido)
    return resposta.data.data
  },

  async meus(config = {}) {
    const resposta = await api.get('/Pedido/meus', config)
    return resposta.data.data
  },
}
