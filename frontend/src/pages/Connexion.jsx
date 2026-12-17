import { useState } from 'react'
import { connecter } from '../api'

export default function Connexion({ onConnexion }) {
  const [nom, setNom] = useState('')
  const [motDePasse, setMotDePasse] = useState('')
  const [erreur, setErreur] = useState('')

  async function envoyer(event) {
    event.preventDefault()
    setErreur('')
    try {
      await connecter(nom, motDePasse)
      onConnexion()
    } catch (e) {
      setErreur(e.message)
    }
  }

  return (
    <section className="connexion">
      <h2>Connexion</h2>
      <form onSubmit={envoyer}>
        <input placeholder="Nom d'utilisateur" value={nom}
          onChange={(e) => setNom(e.target.value)} autoComplete="username" required />
        <input type="password" placeholder="Mot de passe" value={motDePasse}
          onChange={(e) => setMotDePasse(e.target.value)} autoComplete="current-password" required />
        <button className="actif">Se connecter</button>
      </form>
      {erreur && <p className="erreur">{erreur}</p>}
    </section>
  )
}
