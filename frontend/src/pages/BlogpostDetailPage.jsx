import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { getBlogpost } from '../api/blogposts.js'

export default function BlogpostDetailPage() {
  const { id } = useParams()
  const [blogpost, setBlogpost] = useState(null)
  const [status, setStatus] = useState('loading') // loading | success | notfound | error
  const [error, setError] = useState('')

  useEffect(() => {
    // Bij een ander id breekt React het oude verzoek af, zodat altijd de gekozen blogpost verschijnt.
    const controller = new AbortController()
    setStatus('loading')
    getBlogpost(id, controller.signal)
      .then(data => { setBlogpost(data); setStatus('success') })
      .catch(e => {
        if (e.name === 'AbortError') return
        setError(e.message)
        setStatus(e.status === 404 ? 'notfound' : 'error')
      })
    return () => controller.abort()
  }, [id])

  return (
    <article className="detail">
      <p><Link to="/blogposts">← Terug naar blogposts</Link></p>
      {status === 'loading' && <p role="status">Blogpost laden…</p>}
      {status === 'notfound' && <p role="alert">Blogpost {id} bestaat niet.</p>}
      {status === 'error' && <p role="alert">Blogpost kon niet worden geladen. {error}</p>}
      {status === 'success' && (
        <>
          <p className="datum"><time dateTime={blogpost.publicatiedatum}>{new Date(blogpost.publicatiedatum).toLocaleDateString('nl-NL', { day: 'numeric', month: 'long', year: 'numeric' })}</time></p>
          <h1>{blogpost.titel}</h1>
          <p className="leestekst">{blogpost.inhoud}</p>
        </>
      )}
    </article>
  )
}
