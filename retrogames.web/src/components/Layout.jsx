import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useState } from 'react'
import useAutenticacao from '../hooks/useAutenticacao.js'
import { obterMensagemErro } from '../api/erros.js'
import { MensagemErro } from './MensagensEstado.jsx'
import useCarrinho from '../hooks/useCarrinho.js'
import '../App.css'

function Layout() {
  const { usuario, estaAutenticado, ehAdministrador, sair } = useAutenticacao()
  const { quantidadeTotal, erroArmazenamento } = useCarrinho()
  const navegar = useNavigate()
  const [erroSair, setErroSair] = useState('')

  async function encerrarSessao() {
    setErroSair('')
    try {
      await sair()
      navegar('/')
    } catch (erro) {
      setErroSair(obterMensagemErro(erro))
    }
  }

  return (
    <div className="d-flex min-vh-100 flex-column">
      <header>
        <nav className="navbar navbar-expand-md navbar-dark bg-dark">
          <div className="container">
            <NavLink className="navbar-brand marca-retrogames" to="/">
              RetroGames
            </NavLink>
            <button
              className="navbar-toggler"
              type="button"
              data-bs-toggle="collapse"
              data-bs-target="#menuPrincipal"
              aria-controls="menuPrincipal"
              aria-expanded="false"
              aria-label="Abrir ou fechar menu"
            >
              <span className="navbar-toggler-icon" />
            </button>
            <div className="collapse navbar-collapse" id="menuPrincipal">
              <ul className="navbar-nav me-auto">
                <li className="nav-item">
                  <NavLink
                    className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
                    to="/"
                    end
                  >
                    Catálogo
                  </NavLink>
                </li>
              </ul>
              <ul className="navbar-nav align-items-md-center gap-md-2">
                {estaAutenticado ? (
                  <>
                    {!ehAdministrador && (
                      <>
                        <li className="nav-item">
                          <NavLink className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`} to="/carrinho">
                            Carrinho ({quantidadeTotal})
                          </NavLink>
                        </li>
                        <li className="nav-item">
                          <NavLink className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`} to="/pedidos">
                            Meus pedidos
                          </NavLink>
                        </li>
                      </>
                    )}
                    {ehAdministrador && (
                      <li className="nav-item dropdown">
                        <button
                          className="nav-link dropdown-toggle btn btn-link"
                          data-bs-toggle="dropdown"
                          type="button"
                        >
                          Administração
                        </button>
                        <ul className="dropdown-menu dropdown-menu-end">
                          <li>
                            <Link className="dropdown-item" to="/admin/jogos">Jogos</Link>
                          </li>
                          <li>
                            <Link className="dropdown-item" to="/admin/plataformas">Plataformas</Link>
                          </li>
                        </ul>
                      </li>
                    )}
                    <li className="nav-item">
                      <span className="navbar-text">Olá, {usuario?.nome}</span>
                    </li>
                    <li className="nav-item">
                      <button className="btn btn-outline-light btn-sm" onClick={encerrarSessao} type="button">
                        Sair
                      </button>
                    </li>
                  </>
                ) : (
                  <>
                    <li className="nav-item">
                      <NavLink className="nav-link" to="/login">Entrar</NavLink>
                    </li>
                    <li className="nav-item">
                      <NavLink className="nav-link" to="/cadastro">Criar conta</NavLink>
                    </li>
                    <li className="nav-item">
                      <NavLink className="nav-link" to="/carrinho">Carrinho ({quantidadeTotal})</NavLink>
                    </li>
                  </>
                )}
              </ul>
            </div>
          </div>
        </nav>
      </header>

      <main className="container flex-grow-1 py-4">
        {erroSair && <MensagemErro mensagem={erroSair} />}
        {erroArmazenamento && (
          <div className="alert alert-warning" role="alert">{erroArmazenamento}</div>
        )}
        <Outlet />
      </main>

      <footer className="bg-dark py-3 text-center text-light">
        <div className="container">
          <small>RetroGames — catálogo de jogos clássicos</small>
        </div>
      </footer>
    </div>
  )
}

export default Layout
