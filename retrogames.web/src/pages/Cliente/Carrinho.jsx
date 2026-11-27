import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { pedidoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { MensagemErro } from '../../components/MensagensEstado.jsx'
import useCarrinho from '../../hooks/useCarrinho.js'
import { formatarPreco } from '../../lib/formato.js'
import useAutenticacao from '../../hooks/useAutenticacao.js'

function Carrinho() {
  const { itens, total, alterarQuantidade, remover, limpar } = useCarrinho()
  const { estaAutenticado } = useAutenticacao()
  const navegar = useNavigate()
  const [erro, setErro] = useState('')
  const [enviando, setEnviando] = useState(false)

  async function finalizar() {
    setErro('')
    setEnviando(true)
    try {
      await pedidoApi.finalizar({ itens: itens.map(({ idJogo, quantidade }) => ({ idJogo, quantidade })) })
      limpar()
      navegar('/pedidos', { state: { compraConcluida: true } })
    } catch (erroPedido) {
      setErro(obterMensagemErro(erroPedido))
    } finally {
      setEnviando(false)
    }
  }

  return (
    <section>
      <h1 className="h2 mb-4">Carrinho</h1>
      {erro && <MensagemErro mensagem={erro} />}
      {itens.length === 0 ? (
        <div className="alert alert-info">
          Seu carrinho está vazio. <Link to="/">Ver catálogo</Link>
        </div>
      ) : (
        <>
          <div className="table-responsive">
            <table className="table align-middle">
              <thead>
                <tr><th>Jogo</th><th>Preço</th><th style={{ width: '10rem' }}>Quantidade</th><th>Subtotal</th><th /></tr>
              </thead>
              <tbody>
                {itens.map((item) => (
                  <tr key={item.idJogo}>
                    <td>{item.nome}</td>
                    <td>{formatarPreco(item.preco)}</td>
                    <td>
                      <input
                        aria-label={`Quantidade de ${item.nome}`}
                        className="form-control"
                        max={Math.min(10, item.estoque)}
                        min="1"
                        onChange={(evento) => alterarQuantidade(item.idJogo, evento.target.value)}
                        type="number"
                        value={item.quantidade}
                      />
                    </td>
                    <td>{formatarPreco(item.preco * item.quantidade)}</td>
                    <td>
                      <button
                        className="btn btn-outline-danger btn-sm"
                        onClick={() => remover(item.idJogo)}
                        type="button"
                      >
                        Remover
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <div className="d-flex flex-column flex-sm-row align-items-sm-center justify-content-between gap-3">
            <p className="h4 mb-0">Total: {formatarPreco(total)}</p>
            {estaAutenticado ? (
              <button className="btn btn-success" disabled={enviando} onClick={finalizar} type="button">
                {enviando ? 'Finalizando...' : 'Finalizar compra'}
              </button>
            ) : (
              <Link className="btn btn-primary" to="/login?voltarPara=%2Fcarrinho">
                Entre para finalizar a compra
              </Link>
            )}
          </div>
          <p className="form-text mt-2">O preço final é confirmado pela API no momento da compra.</p>
        </>
      )}
    </section>
  )
}

export default Carrinho
