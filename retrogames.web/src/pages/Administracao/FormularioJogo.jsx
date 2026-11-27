import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros.js'
import { condicaoJogoApi, generoApi, jogoApi, plataformaApi } from '../../api/servicos.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'

const formularioVazio = {
  nome: '',
  descricao: '',
  anoLancamento: '',
  preco: '',
  estoque: '',
  idPlataforma: '',
  idCondicaoJogo: '',
  idsGeneros: [],
  ativo: true,
}

function FormularioJogo() {
  const { id } = useParams()
  const navegar = useNavigate()
  const editando = Boolean(id)
  const [formulario, setFormulario] = useState(formularioVazio)
  const [plataformas, setPlataformas] = useState([])
  const [generos, setGeneros] = useState([])
  const [condicoes, setCondicoes] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [erro, setErro] = useState('')
  const [errosCampos, setErrosCampos] = useState({})

  useEffect(() => {
    const controlador = new AbortController()

    async function carregarDados() {
      setCarregando(true)
      setErro('')
      try {
        const [listaPlataformas, listaGeneros, listaCondicoes, jogo] = await Promise.all([
          plataformaApi.listar({ signal: controlador.signal }),
          generoApi.listar({ signal: controlador.signal }),
          condicaoJogoApi.listar({ signal: controlador.signal }),
          editando ? jogoApi.buscarPorId(id, { signal: controlador.signal }) : Promise.resolve(null),
        ])

        if (controlador.signal.aborted) {
          return
        }

        setPlataformas(listaPlataformas)
        setGeneros(listaGeneros)
        setCondicoes(listaCondicoes)

        if (jogo) {
          setFormulario({
            nome: jogo.nome ?? '',
            descricao: jogo.descricao ?? '',
            anoLancamento: jogo.ano == null ? '' : String(jogo.ano),
            preco: String(jogo.preco ?? ''),
            estoque: String(jogo.estoque ?? ''),
            idPlataforma: String(jogo.idPlataforma),
            idCondicaoJogo: String(jogo.idCondicao),
            idsGeneros: jogo.generos.map((genero) => genero.id),
            ativo: jogo.ativo,
          })
        }
      } catch (erroCarregamento) {
        if (!controlador.signal.aborted) {
          setErro(obterMensagemErro(erroCarregamento))
        }
      } finally {
        if (!controlador.signal.aborted) {
          setCarregando(false)
        }
      }
    }

    carregarDados()
    return () => controlador.abort()
  }, [editando, id])

  function atualizarCampo(campo, valor) {
    setFormulario((atual) => ({ ...atual, [campo]: valor }))
    setErrosCampos((atuais) => ({ ...atuais, [campo]: undefined }))
  }

  function alternarGenero(idGenero) {
    const selecionados = formulario.idsGeneros.includes(idGenero)
      ? formulario.idsGeneros.filter((idAtual) => idAtual !== idGenero)
      : [...formulario.idsGeneros, idGenero]
    atualizarCampo('idsGeneros', selecionados)
  }

  async function salvar(evento) {
    evento.preventDefault()
    setSalvando(true)
    setErro('')
    setErrosCampos({})
    const dados = {
      nome: formulario.nome,
      descricao: formulario.descricao || null,
      anoLancamento: Number(formulario.anoLancamento),
      preco: Number(formulario.preco),
      estoque: Number(formulario.estoque),
      idPlataforma: Number(formulario.idPlataforma),
      idCondicaoJogo: Number(formulario.idCondicaoJogo),
      idsGeneros: formulario.idsGeneros.map(Number),
      ...(editando ? { ativo: formulario.ativo } : {}),
    }

    try {
      if (editando) {
        await jogoApi.alterar(id, dados)
      } else {
        await jogoApi.inserir(dados)
      }
      navegar('/admin/jogos')
    } catch (erroSalvamento) {
      setErrosCampos(obterErrosDosCampos(erroSalvamento))
      setErro(obterMensagemErro(erroSalvamento))
    } finally {
      setSalvando(false)
    }
  }

  function classeCampo(campo) {
    return `form-control${errosCampos[campo] ? ' is-invalid' : ''}`
  }

  function classeSelecao(campo) {
    return `form-select${errosCampos[campo] ? ' is-invalid' : ''}`
  }

  function erroCampo(campo) {
    return errosCampos[campo] && <div className="invalid-feedback">{errosCampos[campo]}</div>
  }

  if (carregando) {
    return <Carregando mensagem="Carregando formulário..." />
  }

  return (
    <section>
      <h1 className="h2 mb-4">{editando ? 'Editar jogo' : 'Novo jogo'}</h1>
      {erro && <MensagemErro mensagem={erro} />}
      <form className="card card-body shadow-sm" onSubmit={salvar}>
        <div className="row g-3">
          <div className="col-12 col-md-8">
            <label className="form-label" htmlFor="nomeJogo">Nome</label>
            <input
              className={classeCampo('nome')}
              id="nomeJogo"
              onChange={(evento) => atualizarCampo('nome', evento.target.value)}
              value={formulario.nome}
            />
            {erroCampo('nome')}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="anoJogo">Ano de lançamento</label>
            <input
              className={classeCampo('anoLancamento')}
              id="anoJogo"
              onChange={(evento) => atualizarCampo('anoLancamento', evento.target.value)}
              type="number"
              value={formulario.anoLancamento}
            />
            {erroCampo('anoLancamento')}
          </div>
          <div className="col-12">
            <label className="form-label" htmlFor="descricaoJogo">Descrição</label>
            <textarea
              className={classeCampo('descricao')}
              id="descricaoJogo"
              onChange={(evento) => atualizarCampo('descricao', evento.target.value)}
              rows="3"
              value={formulario.descricao}
            />
            {erroCampo('descricao')}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="precoJogo">Preço</label>
            <input
              className={classeCampo('preco')}
              id="precoJogo"
              min="0"
              onChange={(evento) => atualizarCampo('preco', evento.target.value)}
              step="0.01"
              type="number"
              value={formulario.preco}
            />
            {erroCampo('preco')}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="estoqueJogo">Estoque</label>
            <input
              className={classeCampo('estoque')}
              id="estoqueJogo"
              min="0"
              onChange={(evento) => atualizarCampo('estoque', evento.target.value)}
              type="number"
              value={formulario.estoque}
            />
            {erroCampo('estoque')}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="plataformaJogo">Plataforma</label>
            <select
              className={classeSelecao('idPlataforma')}
              id="plataformaJogo"
              onChange={(evento) => atualizarCampo('idPlataforma', evento.target.value)}
              value={formulario.idPlataforma}
            >
              <option value="">Selecione</option>
              {plataformas.map((plataforma) => (
                <option key={plataforma.id} value={plataforma.id}>{plataforma.nome}</option>
              ))}
            </select>
            {erroCampo('idPlataforma')}
          </div>
          <div className="col-12 col-md-6">
            <label className="form-label" htmlFor="condicaoJogo">Condição</label>
            <select
              className={classeSelecao('idCondicaoJogo')}
              id="condicaoJogo"
              onChange={(evento) => atualizarCampo('idCondicaoJogo', evento.target.value)}
              value={formulario.idCondicaoJogo}
            >
              <option value="">Selecione</option>
              {condicoes.map((condicao) => (
                <option key={condicao.id} value={condicao.id}>{condicao.descricao}</option>
              ))}
            </select>
            {erroCampo('idCondicaoJogo')}
          </div>
          <fieldset className="col-12 col-md-6">
            <legend className="form-label fs-6">Gêneros</legend>
            {generos.map((genero) => (
              <div className="form-check form-check-inline" key={genero.id}>
                <input
                  checked={formulario.idsGeneros.includes(genero.id)}
                  className={`form-check-input${errosCampos.idsGeneros ? ' is-invalid' : ''}`}
                  id={`genero-${genero.id}`}
                  onChange={() => alternarGenero(genero.id)}
                  type="checkbox"
                />
                <label className="form-check-label" htmlFor={`genero-${genero.id}`}>
                  {genero.nome}
                </label>
              </div>
            ))}
            {errosCampos.idsGeneros && (
              <div className="mt-1 small text-danger">{errosCampos.idsGeneros}</div>
            )}
          </fieldset>
          {editando && (
            <div className="col-12">
              <div className="form-check">
                <input
                  checked={formulario.ativo}
                  className="form-check-input"
                  id="jogoAtivo"
                  onChange={(evento) => atualizarCampo('ativo', evento.target.checked)}
                  type="checkbox"
                />
                <label className="form-check-label" htmlFor="jogoAtivo">Ativo</label>
              </div>
            </div>
          )}
        </div>
        <div className="mt-4 d-flex gap-2">
          <button className="btn btn-primary" disabled={salvando} type="submit">
            {salvando ? 'Salvando...' : 'Salvar'}
          </button>
          <Link className="btn btn-outline-secondary" to="/admin/jogos">Cancelar</Link>
        </div>
      </form>
    </section>
  )
}

export default FormularioJogo
