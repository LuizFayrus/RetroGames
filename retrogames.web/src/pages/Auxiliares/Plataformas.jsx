import { useCallback, useEffect, useState } from 'react'
import { obterErrosDosCampos, obterMensagemErro } from '../../api/erros.js'
import { plataformaApi } from '../../api/servicos.js'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'

const plataformaVazia = { nome: '', fabricante: '', anoLancamento: '' }

function Plataformas() {
  const [plataformas, setPlataformas] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erroLista, setErroLista] = useState('')
  const [tentativa, setTentativa] = useState(0)
  const [formulario, setFormulario] = useState(plataformaVazia)
  const [plataformaEditando, setPlataformaEditando] = useState(null)
  const [errosCampos, setErrosCampos] = useState({})
  const [erroFormulario, setErroFormulario] = useState('')
  const [salvando, setSalvando] = useState(false)

  const carregarPlataformas = useCallback(async () => {
    setCarregando(true)
    setErroLista('')
    try {
      setPlataformas(await plataformaApi.listar())
    } catch (erro) {
      setErroLista(obterMensagemErro(erro))
    } finally {
      setCarregando(false)
    }
  }, [])

  useEffect(() => {
    let desmontado = false

    async function buscarPlataformas() {
      setErroLista('')
      try {
        const lista = await plataformaApi.listar()
        if (!desmontado) {
          setPlataformas(lista)
        }
      } catch (erro) {
        if (!desmontado) {
          setErroLista(obterMensagemErro(erro))
        }
      } finally {
        if (!desmontado) {
          setCarregando(false)
        }
      }
    }

    buscarPlataformas()
    return () => {
      desmontado = true
    }
  }, [carregarPlataformas, tentativa])

  function iniciarEdicao(plataforma) {
    setPlataformaEditando(plataforma.id)
    setFormulario({
      nome: plataforma.nome ?? '',
      fabricante: plataforma.fabricante ?? '',
      anoLancamento: plataforma.anoLancamento == null ? '' : String(plataforma.anoLancamento),
    })
    setErrosCampos({})
    setErroFormulario('')
  }

  function limparFormulario() {
    setPlataformaEditando(null)
    setFormulario(plataformaVazia)
    setErrosCampos({})
    setErroFormulario('')
  }

  async function salvar(evento) {
    evento.preventDefault()
    setSalvando(true)
    setErrosCampos({})
    setErroFormulario('')
    const dados = {
      nome: formulario.nome,
      fabricante: formulario.fabricante,
      anoLancamento: Number(formulario.anoLancamento),
    }
    try {
      if (plataformaEditando === null) {
        await plataformaApi.inserir(dados)
      } else {
        await plataformaApi.alterar(plataformaEditando, dados)
      }
      limparFormulario()
      await carregarPlataformas()
    } catch (erro) {
      setErrosCampos(obterErrosDosCampos(erro))
      setErroFormulario(obterMensagemErro(erro))
    } finally {
      setSalvando(false)
    }
  }

  async function excluir(plataforma) {
    if (!window.confirm(`Deseja excluir a plataforma "${plataforma.nome}"?`)) {
      return
    }

    setErroFormulario('')
    try {
      await plataformaApi.excluir(plataforma.id)
      if (plataformaEditando === plataforma.id) {
        limparFormulario()
      }
      await carregarPlataformas()
    } catch (erro) {
      setErroFormulario(obterMensagemErro(erro))
    }
  }

  function campoInvalido(nome) {
    return errosCampos[nome] ? 'form-control is-invalid' : 'form-control'
  }

  return (
    <section>
      <h1 className="h2 mb-4">Administração de plataformas</h1>
      {erroFormulario && <MensagemErro mensagem={erroFormulario} />}

      <form className="card card-body mb-4 shadow-sm" onSubmit={salvar}>
        <h2 className="h5">{plataformaEditando === null ? 'Nova plataforma' : 'Editar plataforma'}</h2>
        <div className="row g-3">
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="nomePlataforma">Nome</label>
            <input
              className={campoInvalido('nome')}
              id="nomePlataforma"
              onChange={(evento) => setFormulario({ ...formulario, nome: evento.target.value })}
              value={formulario.nome}
            />
            {errosCampos.nome && <div className="invalid-feedback">{errosCampos.nome}</div>}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="fabricante">Fabricante</label>
            <input
              className={campoInvalido('fabricante')}
              id="fabricante"
              onChange={(evento) => setFormulario({ ...formulario, fabricante: evento.target.value })}
              value={formulario.fabricante}
            />
            {errosCampos.fabricante && <div className="invalid-feedback">{errosCampos.fabricante}</div>}
          </div>
          <div className="col-12 col-md-4">
            <label className="form-label" htmlFor="anoLancamentoPlataforma">Ano de lançamento</label>
            <input
              className={campoInvalido('anoLancamento')}
              id="anoLancamentoPlataforma"
              onChange={(evento) => setFormulario({ ...formulario, anoLancamento: evento.target.value })}
              type="number"
              value={formulario.anoLancamento}
            />
            {errosCampos.anoLancamento && (
              <div className="invalid-feedback">{errosCampos.anoLancamento}</div>
            )}
          </div>
        </div>
        <div className="mt-3 d-flex gap-2">
          <button className="btn btn-primary" disabled={salvando} type="submit">
            {salvando ? 'Salvando...' : 'Salvar'}
          </button>
          {plataformaEditando !== null && (
            <button className="btn btn-outline-secondary" onClick={limparFormulario} type="button">
              Cancelar edição
            </button>
          )}
        </div>
      </form>

      {carregando ? (
        <Carregando mensagem="Carregando plataformas..." />
      ) : erroLista ? (
        <MensagemErro
          mensagem={erroLista}
          aoTentarNovamente={() => {
            setCarregando(true)
            setTentativa((valor) => valor + 1)
          }}
        />
      ) : plataformas.length === 0 ? (
        <EstadoVazio mensagem="Nenhuma plataforma cadastrada." />
      ) : (
        <div className="table-responsive">
          <table className="table table-striped align-middle">
            <thead>
              <tr><th>Nome</th><th>Fabricante</th><th>Ano</th><th>Ações</th></tr>
            </thead>
            <tbody>
              {plataformas.map((plataforma) => (
                <tr key={plataforma.id}>
                  <td>{plataforma.nome}</td>
                  <td>{plataforma.fabricante || '—'}</td>
                  <td>{plataforma.anoLancamento ?? '—'}</td>
                  <td>
                    <div className="d-flex flex-wrap gap-2">
                      <button
                        className="btn btn-sm btn-outline-primary"
                        onClick={() => iniciarEdicao(plataforma)}
                        type="button"
                      >
                        Editar
                      </button>
                      <button
                        className="btn btn-sm btn-outline-danger"
                        onClick={() => excluir(plataforma)}
                        type="button"
                      >
                        Excluir
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}

export default Plataformas
