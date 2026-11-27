import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros.js'
import { MensagemErro } from '../../components/MensagensEstado.jsx'
import useAutenticacao from '../../hooks/useAutenticacao.js'

function Login() {
  const { entrar } = useAutenticacao()
  const navegar = useNavigate()
  const [parametros] = useSearchParams()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  async function enviar(evento) {
    evento.preventDefault()
    setErro('')
    setEnviando(true)
    try {
      await entrar({ email, senha })
      const destino = parametros.get('voltarPara')
      const voltarParaSeguro =
        destino?.startsWith('/') && !destino.startsWith('//') && !destino.startsWith('/login')
      navegar(voltarParaSeguro ? destino : '/', { replace: true })
    } catch (erroLogin) {
      setErro(obterMensagemErro(erroLogin))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section className="mx-auto" style={{ maxWidth: '28rem' }}>
      <h1 className="h2 mb-4">Entrar</h1>
      {erro && <MensagemErro mensagem={erro} />}
      <form className="card card-body shadow-sm" onSubmit={enviar}>
        <div className="mb-3">
          <label className="form-label" htmlFor="email">E-mail</label>
          <input
            autoComplete="username"
            className="form-control"
            id="email"
            onChange={(evento) => setEmail(evento.target.value)}
            required
            type="email"
            value={email}
          />
        </div>
        <div className="mb-3">
          <label className="form-label" htmlFor="senha">Senha</label>
          <input
            autoComplete="current-password"
            className="form-control"
            id="senha"
            onChange={(evento) => setSenha(evento.target.value)}
            required
            type="password"
            value={senha}
          />
        </div>
        <button className="btn btn-primary" disabled={enviando} type="submit">
          {enviando ? 'Entrando...' : 'Entrar'}
        </button>
      </form>
      <p className="mt-3 text-center">
        Ainda não tem conta? <Link to="/cadastro">Cadastre-se</Link>
        <br />
        <Link to="/">Voltar ao catálogo</Link>
      </p>
    </section>
  )
}

export default Login
