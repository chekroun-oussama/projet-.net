// Le jeton de connexion est gardé dans le navigateur
export const jeton = {
  lire: () => localStorage.getItem('jeton'),
  enregistrer: (valeur) => localStorage.setItem('jeton', valeur),
  supprimer: () => localStorage.removeItem('jeton'),
}

// Appelle le backend et renvoie la réponse en JSON
export async function api(url, method = 'GET', donnees) {
  const headers = {}
  if (donnees) headers['Content-Type'] = 'application/json'
  if (jeton.lire()) headers['Authorization'] = 'Bearer ' + jeton.lire()

  const reponse = await fetch('/api' + url, {
    method,
    headers,
    body: donnees ? JSON.stringify(donnees) : undefined,
  })
  const resultat = await reponse.json().catch(() => null)

  // Jeton absent ou expiré : retour à la page de connexion
  if (reponse.status === 401 && url !== '/login') {
    jeton.supprimer()
    window.location.reload()
  }

  if (!reponse.ok) {
    throw new Error(typeof resultat === 'string' ? resultat : `Erreur ${reponse.status} : l'API est-elle lancée ?`)
  }
  return resultat
}

// Envoie les identifiants et garde le jeton reçu
export async function connecter(nomUtilisateur, motDePasse) {
  try {
    const resultat = await api('/login', 'POST', { nomUtilisateur, motDePasse })
    jeton.enregistrer(resultat.accessToken)
  } catch (e) {
    throw new Error(e.message.includes('401') ? 'Identifiants incorrects.' : e.message)
  }
}
