import { useEffect, useState } from 'react'
import { Link } from 'react-router'

export default function Intro() {
  const [weerTekst, setWeerTekst] = useState('Gegevens laden...')
  const [naam, setNaam] = useState('')
  const [email, setEmail] = useState('')
  const [bericht, setBericht] = useState('')
  const [fouten, setFouten] = useState({})
  const [statusMelding, setStatusMelding] = useState('')

  useEffect(() => {
    fetch('https://api.open-meteo.com/v1/forecast?latitude=52.0705&longitude=4.3007&current_weather=true')
      .then(res => res.json())
      .then(data => {
        const temp = data?.current_weather?.temperature
        const wind = data?.current_weather?.windspeed
        if (temp !== undefined) {
          setWeerTekst(`Het is momenteel ${temp} °C in Den Haag (windsnelheid: ${wind} km/u).`)
        } else {
          setWeerTekst('Weergegevens niet beschikbaar.')
        }
      })
      .catch(() => setWeerTekst('Kon het weer in Den Haag niet laden.'))
  }, [])

  function handleSubmit(e) {
    e.preventDefault()
    const nieuweFouten = {}
    if (!naam.trim()) nieuweFouten.naam = 'Vul je naam in.'
    if (!email.trim() || !email.includes('@')) nieuweFouten.email = 'Vul een geldig e-mailadres in.'
    if (!bericht.trim()) nieuweFouten.bericht = 'Vul een bericht in.'
    setFouten(nieuweFouten)
    setStatusMelding(Object.keys(nieuweFouten).length === 0 ? 'Bericht gecontroleerd en klaar om te verzenden!' : '')
  }

  return (
    <>
      <section className="intro">
        <img src="/foto.PNG" alt="Profielfoto van Kacper Krysiński" />
        <div className="intro-text">
          <h1>Kacper Krysiński</h1>
          <p className="functieomschrijving">HBO-ICT-student | Beginnend webdeveloper</p>
          <p>
            Ik ben een HBO-ICT-student aan De Haagse Hogeschool met interesse
            in webontwikkeling, toegankelijkheid en duurzame digitale oplossingen.
            Op deze portfoliosite deel ik mijn projecten, leerervaringen en mijn
            ontwikkeling binnen de opleiding. Mijn doel is om gebruiksvriendelijke
            producten te bouwen en goed samen te werken binnen technische teams.
          </p>
          <Link to="/projects" className="button">Bekijk Projecten</Link>
        </div>
      </section>

      <section className="vaardigheden">
        <h2>Mijn vaardigheden</h2>
        <p className="tags">
          <span>HTML5</span>
          <span>CSS3</span>
          <span>Git</span>
        </p>
      </section>

      <section className="weer">
        <h2>Weer in Den Haag</h2>
        <div id="weer-resultaat" aria-live="polite">{weerTekst}</div>
      </section>

      <section className="contact">
        <h2>Contact</h2>
        <p>Neem gerust contact met mij op via e-mail of LinkedIn.</p>
        <p>Email: <a href="mailto:25024418@student.hhs.nl">25024418@student.hhs.nl</a></p>
        <p>
          LinkedIn:{' '}
          <a href="https://www.linkedin.com/in/kacper-krysiński-9b8b8b2b/" target="_blank" rel="noreferrer">
            Kacper Krysiński
          </a>
        </p>

        <form id="contactformulier" onSubmit={handleSubmit} noValidate>
          <label htmlFor="naam">Naam</label>
          <input id="naam" value={naam} onChange={e => setNaam(e.target.value)} aria-invalid={Boolean(fouten.naam)} />
          <p id="naam-fout" aria-live="polite">{fouten.naam || ''}</p>

          <label htmlFor="email">E-mailadres</label>
          <input id="email" type="email" value={email} onChange={e => setEmail(e.target.value)} aria-invalid={Boolean(fouten.email)} />
          <p id="email-fout" aria-live="polite">{fouten.email || ''}</p>

          <label htmlFor="bericht">Bericht</label>
          <textarea id="bericht" value={bericht} onChange={e => setBericht(e.target.value)} aria-invalid={Boolean(fouten.bericht)} />
          <p id="bericht-fout" aria-live="polite">{fouten.bericht || ''}</p>

          <button type="submit">Controleer bericht</button>
          <p id="formulier-status" role="status" aria-live="polite">{statusMelding}</p>
        </form>
      </section>
    </>
  )
}