import { Link } from 'react-router'

export default function NotFoundPage() {
  return (
    <section>
      <h1>Pagina niet gevonden</h1>
      <p>Deze pagina bestaat niet. <Link to="/projects">Ga naar de projecten</Link>.</p>
    </section>
  )
}
