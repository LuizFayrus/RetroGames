import { Navigate, Outlet, useLocation } from 'react-router-dom'
import useAutenticacao from '../hooks/useAutenticacao.js'
import { Carregando, MensagemErro } from './MensagensEstado.jsx'

function RotaProtegida({ somenteAdministrador = false }) {
  const localizacao = useLocation()
  const {
    estaAutenticado,
    ehAdministrador,
    carregando,
    erroSessao,
    atualizarUsuarioAtual,
  } = useAutenticacao()

  if (carregando) {
    return <Carregando mensagem="Verificando sessão..." />
  }

  if (erroSessao) {
    return <MensagemErro mensagem={erroSessao} aoTentarNovamente={atualizarUsuarioAtual} />
  }

  if (!estaAutenticado) {
    const voltarPara = `${localizacao.pathname}${localizacao.search}`
    return <Navigate to={`/login?voltarPara=${encodeURIComponent(voltarPara)}`} replace />
  }

  if (somenteAdministrador && !ehAdministrador) {
    return <Navigate to="/" replace />
  }

  return <Outlet />
}

export default RotaProtegida
