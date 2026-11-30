import { useState } from 'react'

// Formulier om een blogpost toe te voegen of te wijzigen.
// Props: blogpost (leeg object = nieuw), onSave (opslaan), onCancel (annuleren).
export default function BlogpostForm({ blogpost, onSave, onCancel }) {
  const [titel, setTitel] = useState(blogpost.titel ?? '')
  const [inhoud, setInhoud] = useState(blogpost.inhoud ?? '')
  const [publicatiedatum, setPublicatiedatum] = useState(blogpost.publicatiedatum?.slice(0, 10) ?? '')
  const [fout, setFout] = useState('')

  async function submit(e) {
    e.preventDefault()
    // React controleert de invoer eerst; de API valideert daarna zelf ook.
    if (titel.trim().length < 2) return setFout('Titel moet minimaal 2 tekens hebben.')
    if (!publicatiedatum) return setFout('Kies een publicatiedatum.')
    setFout('')
    await onSave({ titel, inhoud, publicatiedatum })
  }

  return (
    <form onSubmit={submit} aria-labelledby="blogpost-form-titel">
      <h2 id="blogpost-form-titel">{blogpost.id ? 'Blogpost wijzigen' : 'Nieuwe blogpost'}</h2>
      {fout && <p role="alert">{fout}</p>}
      <p>
        <label htmlFor="b-titel">Titel</label><br />
        <input id="b-titel" value={titel} onChange={e => setTitel(e.target.value)} />
      </p>
      <p>
        <label htmlFor="b-inhoud">Inhoud</label><br />
        <textarea id="b-inhoud" value={inhoud} onChange={e => setInhoud(e.target.value)} />
      </p>
      <p>
        <label htmlFor="b-datum">Publicatiedatum</label><br />
        <input id="b-datum" type="date" value={publicatiedatum} onChange={e => setPublicatiedatum(e.target.value)} />
      </p>
      <button type="submit">Opslaan</button>{' '}
      <button type="button" onClick={onCancel}>Annuleren</button>
    </form>
  )
}
