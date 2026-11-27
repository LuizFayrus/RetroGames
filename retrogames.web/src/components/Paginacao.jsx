function Paginacao({ pagina, totalPaginas, aoMudarPagina }) {
  if (totalPaginas <= 1) {
    return null
  }

  const paginas = Array.from({ length: totalPaginas }, (_, indice) => indice + 1)

  return (
    <nav aria-label="Paginação do catálogo">
      <ul className="pagination justify-content-center flex-wrap">
        <li className={`page-item${pagina <= 1 ? ' disabled' : ''}`}>
          <button
            className="page-link"
            disabled={pagina <= 1}
            onClick={() => aoMudarPagina(pagina - 1)}
            type="button"
          >
            Anterior
          </button>
        </li>
        {paginas.map((numero) => (
          <li className={`page-item${numero === pagina ? ' active' : ''}`} key={numero}>
            <button
              aria-current={numero === pagina ? 'page' : undefined}
              className="page-link"
              onClick={() => aoMudarPagina(numero)}
              type="button"
            >
              {numero}
            </button>
          </li>
        ))}
        <li className={`page-item${pagina >= totalPaginas ? ' disabled' : ''}`}>
          <button
            className="page-link"
            disabled={pagina >= totalPaginas}
            onClick={() => aoMudarPagina(pagina + 1)}
            type="button"
          >
            Próxima
          </button>
        </li>
      </ul>
    </nav>
  )
}

export default Paginacao
