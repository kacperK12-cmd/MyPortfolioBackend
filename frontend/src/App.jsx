import { Link, NavLink, Route, Routes } from 'react-router'
import { useAuth } from './auth/AuthContext.jsx'
import ProjectsPage from './pages/ProjectsPage.jsx'
import ProjectDetailPage from './pages/ProjectDetailPage.jsx'
import BlogpostsPage from './pages/BlogpostsPage.jsx'
import BlogpostDetailPage from './pages/BlogpostDetailPage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import NotFoundPage from './pages/NotFoundPage.jsx'
import Intro from './components/Intro.jsx'

export default function App() {
  const { user, laden, logout } = useAuth()

  return (
    <>
      <header className="kop">
        <Link to="/" className="merk">Kacper Krysinski</Link>
        <nav aria-label="Hoofdmenu">
          <NavLink to="/projects">Projecten</NavLink>
          <NavLink to="/blogposts">Blogposts</NavLink>
        </nav>
        <div className="account">
          {laden ? (
            <span>Aanmeldstatus laden…</span>
          ) : user ? (
            <>
              <span>Ingelogd als {user.email} ({user.rollen.join(', ')})</span>
              <button type="button" onClick={logout}>Uitloggen</button>
            </>
          ) : (
            <>
              <NavLink to="/login">Inloggen</NavLink>
              <NavLink to="/register">Registreren</NavLink>
            </>
          )}
        </div>
      </header>
      <main>
        <Routes>
          <Route path="/" element={<><Intro /><ProjectsPage /></>} />
          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/:id" element={<ProjectDetailPage />} />
          <Route path="/blogposts" element={<BlogpostsPage />} />
          <Route path="/blogposts/:id" element={<BlogpostDetailPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>
      <footer className="voet">
        <p className="meta">Live op Azure, automatisch gepubliceerd met GitHub Actions.</p>
      </footer>
    </>
  )
}
