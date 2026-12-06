import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getProjects } from '../api/projects.js'

export default function ProjectsPage() {
  const [projects, setProjects] = useState([])
  const [status, setStatus] = useState('loading') // loading | success | empty | error
  const [error, setError] = useState('')

  async function load(signal) {
    try {
      const data = await getProjects(signal)
      setProjects(data)
      setStatus(data.length ? 'success' : 'empty')
    } catch (e) {
      if (e.name === 'AbortError') return
      setError(`Projecten konden niet worden geladen. Draait de API? (${e.message})`)
      setStatus('error')
    }
  }

  useEffect(() => {
    const controller = new AbortController()
    load(controller.signal)
    return () => controller.abort()
  }, [])

  return (
    <section>
      <h1>Projecten</h1>
      {error && <p role="alert">{error}</p>}
      {status === 'loading' && <p role="status">Projecten laden…</p>}
      {status === 'empty' && <p>Er zijn nog geen projecten.</p>}
      {status === 'success' && (
        <ul className="lijst">
          {projects.map(p => (
            <li key={p.id}>
              <Link to={`/projects/${p.id}`}>{p.titel}</Link>
              <span className="meta">{p.categorie}</span>
              {p.beschrijving && <p className="samenvatting">{p.beschrijving}</p>}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}