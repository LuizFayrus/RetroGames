import { NavLink, Outlet } from 'react-router-dom'
import '../App.css'

function Layout() {
  return (
    <div className="d-flex min-vh-100 flex-column">
      <header>
        <nav className="navbar navbar-expand-md navbar-dark bg-dark">
          <div className="container">
            <NavLink className="navbar-brand marca-retrogames" to="/">
              RetroGames
            </NavLink>
            <button
              className="navbar-toggler"
              type="button"
              data-bs-toggle="collapse"
              data-bs-target="#menuPrincipal"
              aria-controls="menuPrincipal"
              aria-expanded="false"
              aria-label="Abrir ou fechar menu"
            >
              <span className="navbar-toggler-icon" />
            </button>
            <div className="collapse navbar-collapse" id="menuPrincipal">
              <ul className="navbar-nav me-auto">
                <li className="nav-item">
                  <NavLink
                    className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
                    to="/"
                    end
                  >
                    Catálogo
                  </NavLink>
                </li>
              </ul>
            </div>
          </div>
        </nav>
      </header>

      <main className="container flex-grow-1 py-4">
        <Outlet />
      </main>

      <footer className="bg-dark py-3 text-center text-light">
        <div className="container">
          <small>RetroGames — catálogo de jogos clássicos</small>
        </div>
      </footer>
    </div>
  )
}

export default Layout
