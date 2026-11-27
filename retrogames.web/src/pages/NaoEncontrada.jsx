import { Link } from 'react-router-dom'

function NaoEncontrada() {
  return (
    <section className="py-5 text-center">
      <h1 className="h2">Página não encontrada</h1>
      <p className="mb-4">O endereço acessado não existe.</p>
      <Link className="btn btn-primary" to="/">
        Voltar ao catálogo
      </Link>
    </section>
  )
}

export default NaoEncontrada
