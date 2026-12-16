import { useState } from 'react'
import Etudiants from './pages/Etudiants'
import Matieres from './pages/Matieres'
import Notes from './pages/Notes'
import Classement from './pages/Classement'

const onglets = ['Étudiants', 'Matières', 'Notes', 'Classement']

export default function App() {
  const [onglet, setOnglet] = useState('Étudiants')

  return (
    <main>
      <h1>Gestion de notes d'étudiants</h1>
      <nav>
        {onglets.map((nom) => (
          <button key={nom} className={nom === onglet ? 'actif' : ''} onClick={() => setOnglet(nom)}>
            {nom}
          </button>
        ))}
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
