import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { formatarPreco } from '../../lib/formato.js'
import useCarrinho from '../../hooks/useCarrinho.js'
import useAutenticacao from '../../hooks/useAutenticacao.js'

function DetalheJogo() {
  const { id } = useParams()
  const [jogo, setJogo] = useState(null)
  const [mensagemErro, setMensagemErro] = useState('')
  const [carregando, setCarregando] = useState(true)
  const [tentativa, setTentativa] = useState(0)
  const [mensagemCarrinho, setMensagemCarrinho] = useState('')
  const [erroCarrinho, setErroCarrinho] = useState('')
  const { adicionar } = useCarrinho()
  const { estaAutenticado } = useAutenticacao()

  function adicionarAoCarrinho() {
    setErroCarrinho('')
    setMensagemCarrinho('')
    try {
      adicionar(jogo)
      setMensagemCarrinho('Jogo adicionado ao carrinho.')
    } catch (erro) {
      setErroCarrinho(erro.message)
    }
  }

  useEffect(() => {
    const controlador = new AbortController()

    async function carregarJogo() {
      setCarregando(true)
      setMensagemErro('')
      setJogo(null)
      try {
        const dados = await jogoApi.buscarPorId(id, { signal: controlador.signal })
        setJogo(dados)
      } catch (erro) {
        if (!controlador.signal.aborted) {
          setMensagemErro(obterMensagemErro(erro))
        }
      } finally {
        if (!controlador.signal.aborted) {
          setCarregando(false)
        }
      }
    }

    carregarJogo()
    return () => controlador.abort()
  }, [id, tentativa])

  return (
    <section>
      <Link className="btn btn-link mb-3 px-0" to="/">
        &larr; Voltar ao catálogo
      </Link>

      {carregando ? (
        <Carregando mensagem="Carregando detalhes do jogo..." />
      ) : mensagemErro ? (
        <MensagemErro
          mensagem={mensagemErro}
          aoTentarNovamente={() => setTentativa((valor) => valor + 1)}
        />
      ) : jogo ? (
        <article className="card shadow-sm">
          <div className="card-body p-4">
            <p className="mb-2 text-secondary">{jogo.plataforma}</p>
            <h1 className="h2">{jogo.nome}</h1>
            <p className="text-secondary">
              {jogo.ano ?? 'Ano não informado'} · {jogo.condicao}
            </p>

            {jogo.generos?.length > 0 && (
              <p>
                <strong>Gêneros:</strong> {jogo.generos.map((genero) => genero.nome).join(', ')}
              </p>
            )}

            {jogo.descricao && <p className="my-4">{jogo.descricao}</p>}

            <p className="detalhe-preco mb-2">{formatarPreco(jogo.preco)}</p>
            {jogo.estoque > 0 ? (
              <>
                <p className="text-secondary">Em estoque: {jogo.estoque}</p>
                {estaAutenticado ? (
                  <button className="btn btn-success" onClick={adicionarAoCarrinho} type="button">
                    Adicionar ao carrinho
                  </button>
                ) : (
                  <Link
                    className="btn btn-primary"
                    to={`/login?voltarPara=${encodeURIComponent(`/jogos/${jogo.id}`)}`}
                  >
                    Entre para adicionar ao carrinho
                  </Link>
                )}
              </>
            ) : (
              <p className="fw-semibold text-danger">Esgotado</p>
            )}
            {mensagemCarrinho && <div className="alert alert-success mt-3 mb-0">{mensagemCarrinho}</div>}
            {erroCarrinho && <div className="alert alert-warning mt-3 mb-0">{erroCarrinho}</div>}
          </div>
        </article>
      ) : null}
    </section>
  )
}

export default DetalheJogo
