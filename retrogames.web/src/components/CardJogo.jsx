import { Link } from 'react-router-dom'
import { formatarPreco } from '../lib/formato.js'

function CardJogo({ jogo }) {
  return (
    <article className="card cartao-jogo shadow-sm">
      <div className="card-body d-flex flex-column">
        <p className="mb-2 text-secondary">{jogo.plataforma}</p>
        <h2 className="card-title h5">{jogo.nome}</h2>
        <p className="mb-2">
          {jogo.ano ?? 'Ano não informado'} · {jogo.condicao}
        </p>
        {jogo.generos?.length > 0 && (
          <p className="mb-3 text-secondary">{jogo.generos.join(', ')}</p>
        )}
        <p className="mt-auto mb-2 fs-5 fw-bold text-success">{formatarPreco(jogo.preco)}</p>
        {jogo.estoque > 0 ? (
          <p className="mb-3 small text-secondary">Em estoque: {jogo.estoque}</p>
        ) : (
          <p className="mb-3 small fw-semibold text-danger">Esgotado</p>
        )}
        <Link className="btn btn-outline-primary" to={`/jogos/${jogo.id}`}>
          Ver detalhes
        </Link>
      </div>
    </article>
  )
}

export default CardJogo
