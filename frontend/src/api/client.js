// Teksten die React toont als de API een fout teruggeeft.
const statusTeksten = {
  400: 'De invoer klopt niet.',
  401: 'Je bent niet ingelogd (401). Log in om dit te doen.',
  403: 'Je hebt geen rechten voor deze actie (403). Alleen Editor of Admin mag dit.',
  404: 'Dit item bestaat niet (404).',
}

// CSRF-token ophalen bij de API. De API zet tegelijk de bijbehorende antiforgery-cookie.
async function haalCsrfToken() {
  const response = await fetch('/api/security/csrf', { credentials: 'include', cache: 'no-store' })
  const { token } = await response.json()
  return token
}

// Eén plek die fetch doet. Alle andere API-bestanden gebruiken deze functie.
export async function apiRequest(pad, { body, ...options } = {}) {
  const headers = {}
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  // Bij een schrijfactie (POST, PUT, DELETE) het CSRF-token meesturen.
  const methode = (options.method ?? 'GET').toUpperCase()
  if (methode !== 'GET') headers['X-CSRF-TOKEN'] = await haalCsrfToken()

  const response = await fetch(`/api${pad}`, {
    ...options,
    credentials: 'include', // stuurt de Identity-cookie mee
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  })

  const tekst = await response.text()
  const data = tekst ? JSON.parse(tekst) : null

  if (!response.ok) {
    // Foutdetails van de API toevoegen (bijv. een te zwak wachtwoord).
    let detail = ''
    if (Array.isArray(data)) detail = data.map(e => e.description).join(' ')
    else if (data?.errors) detail = Object.values(data.errors).flat().join(' ')

    const fout = new Error(`${statusTeksten[response.status] ?? `Er ging iets mis (${response.status}).`} ${detail}`.trim())
    fout.status = response.status
    throw fout
  }

  return data
}
