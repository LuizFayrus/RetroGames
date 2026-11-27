import { useEffect, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { pedidoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { formatarPreco } from '../../lib/formato.js'

function MeusPedidos() {
  const localizacao = useLocation()
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    const controlador = new AbortController()

    async function carregar() {
      setCarregando(true)
      setErro('')
      try {
        setPedidos(await pedidoApi.meus({ signal: controlador.signal }))
      } catch (erroPedidos) {
        if (!controlador.signal.aborted) setErro(obterMensagemErro(erroPedidos))
      } finally {
        if (!controlador.signal.aborted) setCarregando(false)
      }
    }

    carregar()
    return () => controlador.abort()
  }, [tentativa])

  return (
    <section>
      <h1 className="h2 mb-4">Meus pedidos</h1>
      {localizacao.state?.compraConcluida && (
        <div className="alert alert-success" role="status">Compra finalizada com sucesso.</div>
      )}
      {carregando ? (
        <Carregando mensagem="Carregando seus pedidos..." />
      ) : erro ? (
        <MensagemErro mensagem={erro} aoTentarNovamente={() => setTentativa((valor) => valor + 1)} />
      ) : pedidos.length === 0 ? (
        <div className="alert alert-info">Você ainda não fez pedidos. <Link to="/">Ver catálogo</Link></div>
      ) : (
        <div className="d-grid gap-3">
          {pedidos.map((pedido) => (
            <article className="card shadow-sm" key={pedido.id}>
              <div className="card-body">
                <div className="d-flex flex-column flex-sm-row justify-content-between gap-2">
                  <h2 className="h5">Pedido #{pedido.id}</h2>
                  <span className="badge text-bg-secondary align-self-start">{pedido.situacao}</span>
                </div>
                <p className="text-secondary">
                  {new Date(pedido.dataPedido).toLocaleString('pt-BR')}
                </p>
                <ul className="list-group list-group-flush mb-3">
                  {pedido.itens.map((item) => (
                    <li className="list-group-item px-0" key={item.idJogo}>
                      {item.nomeJogo} · {item.quantidade} × {formatarPreco(item.precoUnitario)}
                    </li>
                  ))}
                </ul>
                <p className="h5 mb-0">Total: {formatarPreco(pedido.total)}</p>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

export default MeusPedidos
