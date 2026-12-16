// Appelle le backend et renvoie la réponse en JSON
export async function api(url, method = 'GET', donnees) {
  const reponse = await fetch('/api' + url, {
    method,
    headers: donnees ? { 'Content-Type': 'application/json' } : undefined,
    body: donnees ? JSON.stringify(donnees) : undefined,
  })
  const resultat = await reponse.json().catch(() => null)

  if (!reponse.ok) {
    throw new Error(typeof resultat === 'string' ? resultat : `Erreur ${reponse.status} : l'API est-elle lancée ?`)
  }
  return resultat
}
