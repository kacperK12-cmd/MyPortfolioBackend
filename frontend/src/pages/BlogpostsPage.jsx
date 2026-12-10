import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getBlogposts, createBlogpost, updateBlogpost, deleteBlogpost } from '../api/blogposts.js'
import { useAuth } from '../auth/AuthContext.jsx'
import BlogpostForm from '../components/BlogpostForm.jsx'

export default function BlogpostsPage() {
  const { canEdit } = useAuth()
  const [open, setOpen] = useState([]) // ids van uitgeklapte berichten (knop uit opdracht 2)
  const [blogposts, setBlogposts] = useState([])
  const [status, setStatus] = useState('loading') // loading | success | empty | error
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [editing, setEditing] = useState(null) // null = geen formulier, {} = nieuw, blogpost = wijzigen

  async function load(signal) {
    try {
      const data = await getBlogposts(signal)
      setBlogposts(data)
      setStatus(data.length ? 'success' : 'empty')
    } catch (e) {
      if (e.name === 'AbortError') return
      setError(`Blogposts konden niet worden geladen. Draait de API? (${e.message})`)
      setStatus('error')
    }
  }

  useEffect(() => {
    const controller = new AbortController()
    load(controller.signal)
    return () => controller.abort()
  }, [])

  // POST (nieuw) of PUT (wijzigen), daarna de lijst opnieuw ophalen.
  async function save(blogpost) {
    setError(''); setMessage('')
    try {
      if (editing.id) await updateBlogpost(editing.id, blogpost)
      else await createBlogpost(blogpost)
      setMessage(editing.id ? 'Blogpost gewijzigd.' : 'Blogpost toegevoegd.')
      setEditing(null)
      await load()
    } catch (e) {
      setError(e.message)
    }
  }

  // DELETE na bevestiging.
  async function remove(blogpost) {
    if (!window.confirm(`Blogpost '${blogpost.titel}' verwijderen?`)) return
    setError(''); setMessage('')
    try {
      await deleteBlogpost(blogpost.id)
      setMessage('Blogpost verwijderd.')
      await load()
    } catch (e) {
      setError(e.message)
    }
  }

  return (
    <section>
      <h1>Blogposts</h1>
      {message && <p role="status">{message}</p>}
      {error && <p role="alert">{error}</p>}
      {canEdit && !editing && <button type="button" onClick={() => setEditing({})}>Nieuwe blogpost</button>}
      {editing && (
        <BlogpostForm key={editing.id ?? 'nieuw'} blogpost={editing} onSave={save} onCancel={() => setEditing(null)} />
      )}
      {status === 'loading' && <p role="status">Blogposts laden…</p>}
      {status === 'empty' && <p>Er zijn nog geen blogposts.</p>}
      {status === 'success' && (
        <ul className="lijst">
          {[...blogposts].sort((a, b) => new Date(b.publicatiedatum) - new Date(a.publicatiedatum)).map(b => (
            <li key={b.id}>
              <Link to={`/blogposts/${b.id}`}>{b.titel}</Link>
              <span className="meta">{new Date(b.publicatiedatum).toLocaleDateString('nl-NL')}</span>
              {b.inhoud && (
                <>
                  <button
                    type="button"
                    className="toon-knop"
                    aria-expanded={open.includes(b.id)}
                    aria-controls={`bericht-${b.id}`}
                    onClick={() => setOpen(o => (o.includes(b.id) ? o.filter(id => id !== b.id) : [...o, b.id]))}
                  >
                    {open.includes(b.id) ? 'Verberg bericht' : 'Toon bericht'}
                  </button>
                  <p id={`bericht-${b.id}`} className="samenvatting" hidden={!open.includes(b.id)}>{b.inhoud}</p>
                </>
              )}
              {canEdit && (
                <span className="acties">
                  <button type="button" onClick={() => setEditing(b)}>Wijzigen</button>
                  <button type="button" className="gevaar" onClick={() => remove(b)}>Verwijderen</button>
                </span>
              )}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
