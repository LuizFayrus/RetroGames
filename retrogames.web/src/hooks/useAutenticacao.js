import { useContext } from 'react'
import { AutenticacaoContext } from '../contexts/AutenticacaoContext.js'

function useAutenticacao() {
  const contexto = useContext(AutenticacaoContext)
  if (!contexto) {
    throw new Error('useAutenticacao deve ser usado dentro de AutenticacaoProvider.')
  }
  return contexto
}

export default useAutenticacao
