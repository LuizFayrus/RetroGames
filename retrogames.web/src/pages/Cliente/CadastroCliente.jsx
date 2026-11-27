import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros.js'
import { autenticacaoApi } from '../../api/servicos.js'
import { MensagemErro } from '../../components/MensagensEstado.jsx'
import useAutenticacao from '../../hooks/useAutenticacao.js'

function CadastroCliente() {
  const { definirUsuario } = useAutenticacao()
  const navegar = useNavigate()
  const [nome, setNome] = useState('')
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  async function cadastrar(evento) {
    evento.preventDefault()
    setErro('')
    setEnviando(true)
    try {
      const usuario = await autenticacaoApi.cadastrar({ nome, email, senha })
      definirUsuario(usuario)
      navegar('/')
    } catch (erroCadastro) {
      setErro(obterMensagemErro(erroCadastro))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section className="mx-auto" style={{ maxWidth: '32rem' }}>
      <h1 className="h2 mb-4">Criar conta de cliente</h1>
      {erro && <MensagemErro mensagem={erro} />}
      <form className="card card-body shadow-sm" onSubmit={cadastrar}>
        <div className="mb-3">
          <label className="form-label" htmlFor="nome">Nome</label>
          <input
            autoComplete="name"
            className="form-control"
            id="nome"
            maxLength="150"
            onChange={(evento) => setNome(evento.target.value)}
            required
            value={nome}
          />
        </div>
        <div className="mb-3">
          <label className="form-label" htmlFor="email">E-mail</label>
          <input
            autoComplete="email"
            className="form-control"
            id="email"
            maxLength="150"
            onChange={(evento) => setEmail(evento.target.value)}
            required
            type="email"
            value={email}
          />
        </div>
        <div className="mb-3">
          <label className="form-label" htmlFor="senha">Senha</label>
          <input
            autoComplete="new-password"
            className="form-control"
            id="senha"
            maxLength="256"
            minLength="8"
            onChange={(evento) => setSenha(evento.target.value)}
            required
            type="password"
            value={senha}
          />
          <div className="form-text">Use pelo menos 8 caracteres.</div>
        </div>
        <button className="btn btn-primary" disabled={enviando} type="submit">
          {enviando ? 'Criando conta...' : 'Cadastrar'}
        </button>
      </form>
      <p className="mt-3 text-center">
        Já tem uma conta? <Link to="/login">Entrar</Link>
      </p>
    </section>
  )
}

export default CadastroCliente
