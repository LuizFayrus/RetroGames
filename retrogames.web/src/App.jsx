import { Navigate, Route, Routes } from 'react-router-dom'
import RotaProtegida from './components/RotaProtegida.jsx'
import Layout from './components/Layout.jsx'
import Catalogo from './pages/Catalogo/Catalogo.jsx'
import DetalheJogo from './pages/Catalogo/DetalheJogo.jsx'
import NaoEncontrada from './pages/NaoEncontrada.jsx'
import Login from './pages/Login/Login.jsx'
import Plataformas from './pages/Auxiliares/Plataformas.jsx'
import Jogos from './pages/Administracao/Jogos.jsx'
import FormularioJogo from './pages/Administracao/FormularioJogo.jsx'

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<Catalogo />} />
        <Route path="/jogos/:id" element={<DetalheJogo />} />
        <Route path="/login" element={<Login />} />
        <Route element={<RotaProtegida somenteAdministrador />}>
          <Route path="/admin" element={<Navigate to="/admin/jogos" replace />} />
          <Route path="/admin/jogos" element={<Jogos />} />
          <Route path="/admin/jogos/novo" element={<FormularioJogo />} />
          <Route path="/admin/jogos/:id/editar" element={<FormularioJogo />} />
          <Route path="/admin/plataformas" element={<Plataformas />} />
        </Route>
        <Route path="*" element={<NaoEncontrada />} />
      </Route>
    </Routes>
  )
}

export default App
