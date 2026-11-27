import { useCallback, useEffect, useMemo, useState } from 'react'
import { autenticacaoApi } from '../api/servicos.js'
import { AutenticacaoContext } from './AutenticacaoContext.js'

export function AutenticacaoProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erroSessao, setErroSessao] = useState('')

  const atualizarUsuarioAtual = useCallback(async () => {
    setCarregando(true)
    setErroSessao('')
    try {
      const usuarioAtual = await autenticacaoApi.usuarioAtual()
      setUsuario(usuarioAtual)
    } catch (erro) {
      if (erro.response?.status === 401) {
        setUsuario(null)
      } else {
        setErroSessao('Não foi possível verificar a sessão. Confira se a API está disponível.')
      }
    } finally {
      setCarregando(false)
    }
  }, [])

  useEffect(() => {
    let desmontado = false

    async function verificarSessao() {
      try {
        const usuarioAtual = await autenticacaoApi.usuarioAtual()
        if (!desmontado) {
          setUsuario(usuarioAtual)
        }
      } catch (erro) {
        if (!desmontado) {
          if (erro.response?.status === 401) {
            setUsuario(null)
          } else {
            setErroSessao('Não foi possível verificar a sessão. Confira se a API está disponível.')
          }
        }
      } finally {
        if (!desmontado) {
          setCarregando(false)
        }
      }
    }

    verificarSessao()

    function expirarSessao() {
      setUsuario(null)
    }

    window.addEventListener('sessao:expirada', expirarSessao)
    return () => {
      desmontado = true
      window.removeEventListener('sessao:expirada', expirarSessao)
    }
  }, [])

  const entrar = useCallback(async (credenciais) => {
    const usuarioAutenticado = await autenticacaoApi.entrar(credenciais)
    setUsuario(usuarioAutenticado)
    setErroSessao('')
    return usuarioAutenticado
  }, [])

  const definirUsuario = useCallback((usuarioAutenticado) => {
    setUsuario(usuarioAutenticado)
    setErroSessao('')
  }, [])

  const sair = useCallback(async () => {
    await autenticacaoApi.sair()
    setUsuario(null)
    setErroSessao('')
  }, [])

  const valor = useMemo(() => ({
    usuario,
    carregando,
    erroSessao,
    estaAutenticado: Boolean(usuario),
    ehAdministrador: usuario?.perfil === 'Administrador',
    entrar,
    definirUsuario,
    sair,
    atualizarUsuarioAtual,
  }), [usuario, carregando, erroSessao, entrar, definirUsuario, sair, atualizarUsuarioAtual])

  return (
    <AutenticacaoContext.Provider value={valor}>
      {children}
    </AutenticacaoContext.Provider>
  )
}
