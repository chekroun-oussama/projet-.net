import { useEffect, useState } from 'react'
import { api } from '../api'

export default function Notes() {
  const [etudiants, setEtudiants] = useState([])
  const [matieres, setMatieres] = useState([])
  const [etudiantId, setEtudiantId] = useState('')
  const [matiereId, setMatiereId] = useState('')
  const [valeur, setValeur] = useState('')
  const [notes, setNotes] = useState([])
  const [erreur, setErreur] = useState('')

  useEffect(() => {
    api('/etudiants').then(setEtudiants).catch((e) => setErreur(e.message))
    api('/matieres').then(setMatieres).catch((e) => setErreur(e.message))
  }, [])

  // Exécute une action puis recharge les notes de l'étudiant
  async function executer(action, id = etudiantId) {
    setErreur('')
    try {
      await action()
      setNotes(id ? await api(`/etudiants/${id}/notes`) : [])
    } catch (e) {
      setErreur(e.message)
    }
  }

  function choisirEtudiant(id) {
    setEtudiantId(id)
    executer(async () => {}, id)
  }

  function ajouter(event) {
    event.preventDefault()
    executer(async () => {
      await api('/notes', 'POST', {
        etudiantId: Number(etudiantId),
        matiereId: Number(matiereId),
        valeur: Number(valeur),
      })
      setValeur('')
    })
  }

  function modifier(note) {
    const saisie = prompt('Nouvelle note (sur 20) :', note.valeur)
    if (saisie === null || saisie.trim() === '') return

    const nouvelle = Number(saisie.replace(',', '.'))
    if (Number.isNaN(nouvelle)) return setErreur('La note doit être un nombre.')
    executer(() => api(`/notes/${note.id}`, 'PUT', { ...note, valeur: nouvelle }))
  }

  function supprimer(note) {
    if (confirm('Supprimer cette note ?')) {
      executer(() => api(`/notes/${note.id}`, 'DELETE'))
    }
  }

  const nomMatiere = (id) => matieres.find((m) => m.id === id)?.nom

  return (
    <>
      <form onSubmit={ajouter}>
        <label className="champ">
          Étudiant
          <select value={etudiantId} onChange={(e) => choisirEtudiant(e.target.value)} required>
            <option value="" disabled>Choisir un étudiant</option>
            {etudiants.map((e) => <option key={e.id} value={e.id}>{e.nom} {e.prenom}</option>)}
          </select>
        </label>
        <label className="champ">
          Matière
          <select value={matiereId} onChange={(e) => setMatiereId(e.target.value)} required>
            <option value="" disabled>Choisir une matière</option>
            {matieres.map((m) => <option key={m.id} value={m.id}>{m.nom}</option>)}
          </select>
        </label>
        <label className="champ">
          Note / 20
          <input type="number" min="0" max="20" step="0.25" placeholder="ex. 14,5" style={{ width: 110 }}
            value={valeur} onChange={(e) => setValeur(e.target.value)} required />
        </label>
        <button className="principal">Ajouter</button>
      </form>
      {erreur && <p className="erreur">{erreur}</p>}
      {!etudiantId && <p>Choisissez un étudiant pour voir ses notes.</p>}
      {etudiantId && (
        <table>
          <thead>
            <tr><th>Matière</th><th>Note</th><th>Date</th><th>Actions</th></tr>
          </thead>
          <tbody>
            {notes.map((n) => (
              <tr key={n.id}>
                <td>{nomMatiere(n.matiereId)}</td>
                <td>{n.valeur}</td>
                <td>{n.date}</td>
                <td>
                  <button onClick={() => modifier(n)}>Modifier</button>
                  <button onClick={() => supprimer(n)}>Supprimer</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}
