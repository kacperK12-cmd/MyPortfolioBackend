import { useState } from 'react'

// Formulier om een project toe te voegen of te wijzigen.
// Props: project (leeg object = nieuw), onSave (opslaan), onCancel (annuleren).
export default function ProjectForm({ project, onSave, onCancel }) {
  const [titel, setTitel] = useState(project.titel ?? '')
  const [beschrijving, setBeschrijving] = useState(project.beschrijving ?? '')
  const [categorie, setCategorie] = useState(project.categorie ?? '')
  const [gitHubUrl, setGitHubUrl] = useState(project.gitHubUrl ?? '')
  const [datum, setDatum] = useState(project.datum?.slice(0, 10) ?? '')
  const [fout, setFout] = useState('')

  async function submit(e) {
    e.preventDefault()
    // React controleert de invoer eerst; de API valideert daarna zelf ook.
    if (titel.trim().length < 2) return setFout('Titel moet minimaal 2 tekens hebben.')
    if (!datum) return setFout('Kies een datum.')
    setFout('')
    await onSave({ titel, beschrijving, categorie, gitHubUrl, datum })
  }

  return (
    <form onSubmit={submit} aria-labelledby="project-form-titel">
      <h2 id="project-form-titel">{project.id ? 'Project wijzigen' : 'Nieuw project'}</h2>
      {fout && <p role="alert">{fout}</p>}
      <p>
        <label htmlFor="p-titel">Titel</label><br />
        <input id="p-titel" value={titel} onChange={e => setTitel(e.target.value)} />
      </p>
      <p>
        <label htmlFor="p-beschrijving">Beschrijving</label><br />
        <textarea id="p-beschrijving" value={beschrijving} onChange={e => setBeschrijving(e.target.value)} />
      </p>
      <p>
        <label htmlFor="p-categorie">Categorie</label><br />
        <input id="p-categorie" value={categorie} onChange={e => setCategorie(e.target.value)} />
      </p>
      <p>
        <label htmlFor="p-github">GitHub-URL</label><br />
        <input id="p-github" value={gitHubUrl} onChange={e => setGitHubUrl(e.target.value)} />
      </p>
      <p>
        <label htmlFor="p-datum">Datum</label><br />
        <input id="p-datum" type="date" value={datum} onChange={e => setDatum(e.target.value)} />
      </p>
      <button type="submit">Opslaan</button>{' '}
      <button type="button" onClick={onCancel}>Annuleren</button>
    </form>
  )
}
