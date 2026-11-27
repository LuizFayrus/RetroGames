export function Carregando({ mensagem = 'Carregando...' }) {
  return (
    <p className="py-4 text-center text-secondary" role="status">
      {mensagem}
    </p>
  )
}

export function MensagemErro({ mensagem, aoTentarNovamente }) {
  return (
    <div className="alert alert-danger" role="alert">
      <p className="mb-3">{mensagem}</p>
      {aoTentarNovamente && (
        <button className="btn btn-outline-danger" onClick={aoTentarNovamente} type="button">
          Tentar novamente
        </button>
      )}
    </div>
  )
}

export function EstadoVazio({ mensagem = 'Nenhum resultado encontrado.' }) {
  return (
    <p className="alert alert-secondary text-center" role="status">
      {mensagem}
    </p>
  )
}
