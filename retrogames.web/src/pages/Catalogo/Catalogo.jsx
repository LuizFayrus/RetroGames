import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { generoApi, jogoApi, plataformaApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import CardJogo from '../../components/CardJogo.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'
import Paginacao from '../../components/Paginacao.jsx'

const TAMANHO_PAGINA = 12

function Catalogo() {
  const [parametros, setParametros] = useSearchParams()
  const busca = parametros.get('busca') ?? ''
  const idPlataforma = parametros.get('idPlataforma') ?? ''
  const idGenero = parametros.get('idGenero') ?? ''
  const pagina = Math.max(1, Number(parametros.get('pagina')) || 1)

  const [plataformas, setPlataformas] = useState([])
  const [generos, setGeneros] = useState([])
  const [erroFiltros, setErroFiltros] = useState('')
  const [tentativaFiltros, setTentativaFiltros] = useState(0)
  const [resultado, setResultado] = useState(null)
  const [erroJogos, setErroJogos] = useState('')
  const [carregandoJogos, setCarregandoJogos] = useState(true)
  const [tentativaJogos, setTentativaJogos] = useState(0)

  useEffect(() => {
    const controlador = new AbortController()

    async function carregarFiltros() {
      setErroFiltros('')
      try {
        const [listaPlataformas, listaGeneros] = await Promise.all([
          plataformaApi.listar({ signal: controlador.signal }),
          generoApi.listar({ signal: controlador.signal }),
        ])
        setPlataformas(listaPlataformas)
        setGeneros(listaGeneros)
      } catch (erro) {
        if (!controlador.signal.aborted) {
          setErroFiltros(obterMensagemErro(erro))
        }
      }
    }

    carregarFiltros()
    return () => controlador.abort()
  }, [tentativaFiltros])

  useEffect(() => {
    const controlador = new AbortController()

    async function carregarJogos() {
      setCarregandoJogos(true)
      setErroJogos('')
      try {
        const filtros = {
          pagina,
          tamanhoPagina: TAMANHO_PAGINA,
          ...(busca ? { busca } : {}),
          ...(idPlataforma ? { idPlataforma } : {}),
          ...(idGenero ? { idGenero } : {}),
        }
        const dados = await jogoApi.listar(filtros, { signal: controlador.signal })
        setResultado(dados)
      } catch (erro) {
        if (!controlador.signal.aborted) {
          setErroJogos(obterMensagemErro(erro))
        }
      } finally {
        if (!controlador.signal.aborted) {
          setCarregandoJogos(false)
        }
      }
    }

    carregarJogos()
    return () => controlador.abort()
  }, [busca, idGenero, idPlataforma, pagina, tentativaJogos])

  function atualizarFiltro(nome, valor) {
    const novosParametros = new URLSearchParams(parametros)
    if (valor) {
      novosParametros.set(nome, valor)
    } else {
      novosParametros.delete(nome)
    }
    novosParametros.delete('pagina')
    setParametros(novosParametros)
  }

  function mudarPagina(novaPagina) {
    const novosParametros = new URLSearchParams(parametros)
    novosParametros.set('pagina', String(novaPagina))
    setParametros(novosParametros)
  }

  return (
    <section>
      <div className="mb-4">
        <h1 className="h2 mb-2">Catálogo de jogos</h1>
        <p className="text-secondary">Encontre seu próximo clássico favorito.</p>
      </div>

      {erroFiltros && (
        <MensagemErro
          mensagem={erroFiltros}
          aoTentarNovamente={() => setTentativaFiltros((valor) => valor + 1)}
        />
      )}

      <div className="row g-3 mb-4">
        <div className="col-12 col-md-4">
          <label className="form-label" htmlFor="busca">Buscar por nome</label>
          <input
            className="form-control"
            id="busca"
            onChange={(evento) => atualizarFiltro('busca', evento.target.value)}
            placeholder="Ex.: Mario"
            type="search"
            value={busca}
          />
        </div>
        <div className="col-12 col-md-4">
          <label className="form-label" htmlFor="plataforma">Plataforma</label>
          <select
            className="form-select"
            id="plataforma"
            onChange={(evento) => atualizarFiltro('idPlataforma', evento.target.value)}
            value={idPlataforma}
          >
            <option value="">Todas as plataformas</option>
            {plataformas.map((plataforma) => (
              <option key={plataforma.id} value={plataforma.id}>{plataforma.nome}</option>
            ))}
          </select>
        </div>
        <div className="col-12 col-md-4">
          <label className="form-label" htmlFor="genero">Gênero</label>
          <select
            className="form-select"
            id="genero"
            onChange={(evento) => atualizarFiltro('idGenero', evento.target.value)}
            value={idGenero}
          >
            <option value="">Todos os gêneros</option>
            {generos.map((genero) => (
              <option key={genero.id} value={genero.id}>{genero.nome}</option>
            ))}
          </select>
        </div>
      </div>

      {carregandoJogos ? (
        <Carregando mensagem="Carregando jogos..." />
      ) : erroJogos ? (
        <MensagemErro
          mensagem={erroJogos}
          aoTentarNovamente={() => setTentativaJogos((valor) => valor + 1)}
        />
      ) : resultado?.itens?.length ? (
        <>
          <div className="row g-3">
            {resultado.itens.map((jogo) => (
              <div className="col-12 col-sm-6 col-lg-4" key={jogo.id}>
                <CardJogo jogo={jogo} />
              </div>
            ))}
          </div>
          <p className="mt-4 text-center text-secondary">
            {resultado.totalItens} jogo(s) encontrado(s)
          </p>
          <Paginacao
            aoMudarPagina={mudarPagina}
            pagina={resultado.pagina}
            totalPaginas={resultado.totalPaginas}
          />
        </>
      ) : (
        <EstadoVazio mensagem="Nenhum jogo encontrado para esses filtros." />
      )}
    </section>
  )
}

export default Catalogo
