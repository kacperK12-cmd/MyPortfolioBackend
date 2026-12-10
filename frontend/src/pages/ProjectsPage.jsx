import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getProjects, createProject, updateProject, deleteProject } from '../api/projects.js'
import { useAuth } from '../auth/AuthContext.jsx'
import ProjectForm from '../components/ProjectForm.jsx'

export default function ProjectsPage() {
  const { canEdit } = useAuth()
  const [projects, setProjects] = useState([])
  const [status, setStatus] = useState('loading') // loading | success | empty | error
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [editing, setEditing] = useState(null) // null = geen formulier, {} = nieuw, project = wijzigen
  const [filter, setFilter] = useState('alle') // categoriefilter uit opdracht 2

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

  // POST (nieuw) of PUT (wijzigen), daarna de lijst opnieuw ophalen.
  async function save(project) {
    setError(''); setMessage('')
    try {
      if (editing.id) await updateProject(editing.id, project)
      else await createProject(project)
      setMessage(editing.id ? 'Project gewijzigd.' : 'Project toegevoegd.')
      setEditing(null)
      await load()
    } catch (e) {
      setError(e.message)
    }
  }

  // DELETE na bevestiging.
  async function remove(project) {
    if (!window.confirm(`Project '${project.titel}' verwijderen?`)) return
    setError(''); setMessage('')
    try {
      await deleteProject(project.id)
      setMessage('Project verwijderd.')
      await load()
    } catch (e) {
      setError(e.message)
    }
  }

  return (
    <section>
      <h1>Projecten</h1>
      {message && <p role="status">{message}</p>}
      {error && <p role="alert">{error}</p>}
      {canEdit && !editing && <button type="button" onClick={() => setEditing({})}>Nieuw project</button>}
      {editing && (
        <ProjectForm key={editing.id ?? 'nieuw'} project={editing} onSave={save} onCancel={() => setEditing(null)} />
      )}
      {status === 'loading' && <p role="status">Projecten laden…</p>}
      {status === 'empty' && <p>Er zijn nog geen projecten.</p>}
      {status === 'success' && (
        <>
        <div className="filter">
        <label htmlFor="project-filter">Filter op categorie</label>
        <select id="project-filter" value={filter} onChange={e => setFilter(e.target.value)}>
          <option value="alle">Alle</option>
          {[...new Set(projects.map(p => p.categorie).filter(Boolean))].map(c => (
            <option key={c} value={c}>{c}</option>
          ))}
        </select>
        </div>
        <ul className="lijst">
          {projects.filter(p => filter === 'alle' || p.categorie === filter).map(p => (
            <li key={p.id}>
              <Link to={`/projects/${p.id}`}>{p.titel}</Link>
              <span className="meta">{p.categorie}</span>
              {p.beschrijving && <p className="samenvatting">{p.beschrijving}</p>}
              {canEdit && (
                <span className="acties">
                  <button type="button" onClick={() => setEditing(p)}>Wijzigen</button>
                  <button type="button" className="gevaar" onClick={() => remove(p)}>Verwijderen</button>
                </span>
              )}
            </li>
          ))}
        </ul>
        </>
      )}
    </section>
  )
}
