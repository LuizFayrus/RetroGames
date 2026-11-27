import { useCallback, useMemo, useState } from 'react'
import { CarrinhoContext } from './CarrinhoContext.js'
import useAutenticacao from '../hooks/useAutenticacao.js'

const CHAVE_CARRINHO = 'retrogames.carrinho'
function carregarCarrinho() {
  try {
    const salvo = localStorage.getItem(CHAVE_CARRINHO)
    if (!salvo) return { itens: [], erro: '' }

    const itens = JSON.parse(salvo)
    if (!Array.isArray(itens)) throw new Error('Formato inválido')

    return { itens, erro: '' }
  } catch {
    return { itens: [], erro: 'Não foi possível carregar o carrinho salvo neste navegador.' }
  }
}

export function CarrinhoProvider({ children }) {
  const { estaAutenticado } = useAutenticacao()
  const [inicial] = useState(carregarCarrinho)
  const [itens, setItens] = useState(inicial.itens)
  const [erroArmazenamento, setErroArmazenamento] = useState(inicial.erro)

  const salvar = useCallback((proximosItens) => {
    setItens(proximosItens)
    try {
      localStorage.setItem(CHAVE_CARRINHO, JSON.stringify(proximosItens))
      setErroArmazenamento('')
    } catch {
      setErroArmazenamento('Não foi possível salvar o carrinho neste navegador.')
    }
  }, [])

  const adicionar = useCallback((jogo) => {
    if (!estaAutenticado) {
      throw new Error('Entre na sua conta antes de adicionar jogos ao carrinho.')
    }

    const quantidadeMaxima = Math.min(10, jogo.estoque)
    if (quantidadeMaxima < 1) throw new Error('Este jogo está esgotado.')

    const existente = itens.find((item) => item.idJogo === jogo.id)
    const quantidade = (existente?.quantidade ?? 0) + 1
    if (quantidade > quantidadeMaxima) {
      throw new Error(`A quantidade máxima disponível é ${quantidadeMaxima}.`)
    }

    const itemAtualizado = {
      idJogo: jogo.id,
      nome: jogo.nome,
      preco: jogo.preco,
      estoque: jogo.estoque,
      quantidade,
    }
    salvar(existente
      ? itens.map((item) => item.idJogo === jogo.id ? itemAtualizado : item)
      : [...itens, itemAtualizado])
  }, [itens, salvar, estaAutenticado])

  const alterarQuantidade = useCallback((idJogo, quantidade) => {
    const item = itens.find((atual) => atual.idJogo === idJogo)
    if (!item) return
    const limite = Math.min(10, item.estoque)
    const quantidadeAjustada = Math.max(1, Math.min(limite, Number(quantidade)))
    salvar(itens.map((atual) => atual.idJogo === idJogo
      ? { ...atual, quantidade: quantidadeAjustada }
      : atual))
  }, [itens, salvar])

  const remover = useCallback((idJogo) => {
    salvar(itens.filter((item) => item.idJogo !== idJogo))
  }, [itens, salvar])

  const limpar = useCallback(() => {
    salvar([])
  }, [salvar])

  const valor = useMemo(() => ({
    itens,
    erroArmazenamento,
    quantidadeTotal: itens.reduce((total, item) => total + item.quantidade, 0),
    total: itens.reduce((total, item) => total + item.preco * item.quantidade, 0),
    adicionar,
    alterarQuantidade,
    remover,
    limpar,
  }), [itens, erroArmazenamento, adicionar, alterarQuantidade, remover, limpar])

  return <CarrinhoContext.Provider value={valor}>{children}</CarrinhoContext.Provider>
}
