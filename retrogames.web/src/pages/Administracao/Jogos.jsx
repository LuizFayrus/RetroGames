import { useCallback, useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { obterMensagemErro } from '../../api/erros.js'
import { jogoApi } from '../../api/servicos.js'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import Paginacao from '../../components/Paginacao.jsx'
import { formatarPreco } from '../../lib/formato.js'

const TAMANHO_PAGINA = 12

function Jogos() {
  const [busca, setBusca] = useState('')
  const [buscaAplicada, setBuscaAplicada] = useState('')
  const [pagina, setPagina] = useState(1)
  const [resultado, setResultado] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  const carregarJogos = useCallback(async () => {
    setCarregando(true)
    setErro('')
    try {
      const dados = await jogoApi.listar({
        busca: buscaAplicada || undefined,
        pagina,
        tamanhoPagina: TAMANHO_PAGINA,
        incluirInativos: true,
      })
      setResultado(dados)
    } catch (erroCarregamento) {
      setErro(obterMensagemErro(erroCarregamento))
    } finally {
      setCarregando(false)
    }
  }, [buscaAplicada, pagina])

  useEffect(() => {
    let desmontado = false

    async function buscarJogos() {
      setErro('')
      try {
        const dados = await jogoApi.listar({
          busca: buscaAplicada || undefined,
          pagina,
          tamanhoPagina: TAMANHO_PAGINA,
          incluirInativos: true,
        })
        if (!desmontado) {
          setResultado(dados)
        }
      } catch (erroCarregamento) {
        if (!desmontado) {
          setErro(obterMensagemErro(erroCarregamento))
        }
      } finally {
        if (!desmontado) {
          setCarregando(false)
        }
      }
    }

    buscarJogos()
    return () => {
      desmontado = true
    }
  }, [buscaAplicada, pagina, tentativa])

  function pesquisar(evento) {
    evento.preventDefault()
    const buscaNova = busca.trim()
    if (buscaNova === buscaAplicada) {
      setCarregando(true)
      setTentativa((valor) => valor + 1)
      return
    }

    setCarregando(true)
    setPagina(1)
    setBuscaAplicada(buscaNova)
  }

  function mudarPagina(novaPagina) {
    if (novaPagina === pagina) {
      return
    }
    setCarregando(true)
    setPagina(novaPagina)
  }

  async function desativar(jogo) {
    if (!window.confirm(`Deseja desativar "${jogo.nome}"?`)) {
      return
    }

    setErro('')
    try {
      await jogoApi.desativar(jogo.id)
      await carregarJogos()
    } catch (erroDesativacao) {
      setErro(obterMensagemErro(erroDesativacao))
    }
  }

  return (
    <section>
      <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mb-4">
        <h1 className="h2 mb-0">Administração de jogos</h1>
        <Link className="btn btn-primary" to="/admin/jogos/novo">Novo jogo</Link>
      </div>

      <form className="row g-2 mb-4" onSubmit={pesquisar}>
        <div className="col">
          <label className="visually-hidden" htmlFor="buscaAdminJogos">Buscar jogos</label>
          <input
            className="form-control"
            id="buscaAdminJogos"
            onChange={(evento) => setBusca(evento.target.value)}
            placeholder="Buscar por nome"
            value={busca}
          />
        </div>
        <div className="col-auto">
          <button className="btn btn-outline-primary" type="submit">Buscar</button>
        </div>
      </form>

      {carregando ? (
        <Carregando mensagem="Carregando jogos..." />
      ) : erro ? (
        <MensagemErro
          mensagem={erro}
          aoTentarNovamente={() => {
            setCarregando(true)
            setTentativa((valor) => valor + 1)
          }}
        />
      ) : !resultado?.itens?.length ? (
        <EstadoVazio mensagem="Nenhum jogo cadastrado." />
      ) : (
        <>
          <div className="table-responsive">
            <table className="table table-striped align-middle">
              <thead>
                <tr><th>Jogo</th><th>Plataforma</th><th>Preço</th><th>Estoque</th><th>Situação</th><th>Ações</th></tr>
              </thead>
              <tbody>
                {resultado.itens.map((jogo) => (
                  <tr key={jogo.id}>
                    <td>{jogo.nome}</td>
                    <td>{jogo.plataforma}</td>
                    <td>{formatarPreco(jogo.preco)}</td>
                    <td>{jogo.estoque}</td>
                    <td>
                      <span className={`badge ${jogo.ativo ? 'text-bg-success' : 'text-bg-secondary'}`}>
                        {jogo.ativo ? 'Ativo' : 'Inativo'}
                      </span>
                    </td>
                    <td>
                      <div className="d-flex flex-wrap gap-2">
                        <Link className="btn btn-sm btn-outline-primary" to={`/admin/jogos/${jogo.id}/editar`}>
                          Editar
                        </Link>
                        {jogo.ativo && (
                          <button
                            className="btn btn-sm btn-outline-danger"
                            onClick={() => desativar(jogo)}
                            type="button"
                          >
                            Desativar
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Paginacao
            aoMudarPagina={mudarPagina}
            pagina={resultado.pagina}
            totalPaginas={resultado.totalPaginas}
          />
        </>
      )}
    </section>
  )
}

export default Jogos
