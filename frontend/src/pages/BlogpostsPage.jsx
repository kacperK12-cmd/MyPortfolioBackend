import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { getBlogposts } from '../api/blogposts.js'

export default function BlogpostsPage() {
  const [blogposts, setBlogposts] = useState([])
  const [status, setStatus] = useState('loading') // loading | success | empty | error
  const [error, setError] = useState('')

  async function load(signal) {
    try {
      const data = await getBlogposts(signal)
      setBlogposts(data)
      setStatus(data.length ? 'success' : 'empty')
    } catch (e) {
      if (e.name === 'AbortError') return
      setError(e.message)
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
      <h1>Blogposts</h1>
      {status === 'loading' && <p role="status">Blogposts laden…</p>}
      {status === 'error' && <p role="alert">Blogposts konden niet worden geladen. {error}</p>}
      {status === 'empty' && <p>Er zijn nog geen blogposts.</p>}
      {status === 'success' && (
        <ul>
          {blogposts.map(b => (
            <li key={b.id}>
              <Link to={`/blogposts/${b.id}`}>{b.titel}</Link> – {new Date(b.publicatiedatum).toLocaleDateString('nl-NL')}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
