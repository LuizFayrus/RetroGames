import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { formatarPreco } from '../../lib/formato.js'

function DetalheJogo() {
  const { id } = useParams()
  const [jogo, setJogo] = useState(null)
  const [mensagemErro, setMensagemErro] = useState('')
  const [carregando, setCarregando] = useState(true)
  const [tentativa, setTentativa] = useState(0)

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
              <p className="text-secondary">Em estoque: {jogo.estoque}</p>
            ) : (
              <p className="fw-semibold text-danger">Esgotado</p>
            )}
          </div>
        </article>
      ) : null}
    </section>
  )
}

export default DetalheJogo
