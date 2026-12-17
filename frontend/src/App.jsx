import { useState } from 'react'
import { jeton } from './api'
import Connexion from './pages/Connexion'
import Etudiants from './pages/Etudiants'
import Matieres from './pages/Matieres'
import Notes from './pages/Notes'
import Classement from './pages/Classement'

const onglets = ['Étudiants', 'Matières', 'Notes', 'Classement']

export default function App() {
  const [onglet, setOnglet] = useState('Étudiants')
  const [connecte, setConnecte] = useState(Boolean(jeton.lire()))

  function deconnecter() {
    jeton.supprimer()
    setConnecte(false)
  }

  if (!connecte) {
    return (
      <main className="page-connexion">
        <h1>Gestion de notes d'étudiants</h1>
        <Connexion onConnexion={() => setConnecte(true)} />
      </main>
    )
  }

  return (
    <main>
      <h1>Gestion de notes d'étudiants</h1>
      <nav>
        {onglets.map((nom) => (
          <button key={nom} className={nom === onglet ? 'actif' : ''} onClick={() => setOnglet(nom)}>
            {nom}
          </button>
        ))}
        <button className="deconnexion" onClick={deconnecter}>Se déconnecter</button>
      </nav>
      <section>
        <h2>{onglet}</h2>
        {onglet === 'Étudiants' && <Etudiants />}
        {onglet === 'Matières' && <Matieres />}
        {onglet === 'Notes' && <Notes />}
        {onglet === 'Classement' && <Classement />}
      </section>
    </main>
  )
}
