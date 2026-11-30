import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { getProject } from '../api/projects.js'

export default function ProjectDetailPage() {
  const { id } = useParams()
  const [project, setProject] = useState(null)
  const [status, setStatus] = useState('loading') // loading | success | notfound | error
  const [error, setError] = useState('')

  useEffect(() => {
    // Bij een ander id breekt React het oude verzoek af, zodat altijd het gekozen project verschijnt.
    const controller = new AbortController()
    setStatus('loading')
    getProject(id, controller.signal)
      .then(data => { setProject(data); setStatus('success') })
      .catch(e => {
        if (e.name === 'AbortError') return
        setError(e.message)
        setStatus(e.status === 404 ? 'notfound' : 'error')
      })
    return () => controller.abort()
  }, [id])

  return (
    <article className="detail">
      <p><Link to="/projects">← Terug naar projecten</Link></p>
      {status === 'loading' && <p role="status">Project laden…</p>}
      {status === 'notfound' && <p role="alert">Project {id} bestaat niet.</p>}
      {status === 'error' && <p role="alert">Project kon niet worden geladen. {error}</p>}
      {status === 'success' && (
        <>
          <h1>{project.titel}</h1>
          <p className="lead">{project.beschrijving}</p>
          {project.gitHubUrl && <a className="knop" href={project.gitHubUrl}>Bekijk op GitHub</a>}
          <dl>
            <dt>Categorie</dt><dd>{project.categorie}</dd>
            <dt>Datum</dt><dd>{new Date(project.datum).toLocaleDateString('nl-NL')}</dd>
          </dl>
        </>
      )}
    </article>
  )
}
