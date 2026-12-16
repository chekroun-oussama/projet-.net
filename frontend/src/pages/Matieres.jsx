import { useEffect, useState } from 'react'
import { api } from '../api'

const vide = { nom: '', coefficient: 1 }

export default function Matieres() {
  const [matieres, setMatieres] = useState([])
  const [formulaire, setFormulaire] = useState(vide)
  const [erreur, setErreur] = useState('')

  // Charge les matières avec la moyenne de chacune
  async function charger() {
    const liste = await api('/matieres')
    for (const matiere of liste) {
      const resultat = await api(`/matieres/${matiere.id}/moyenne`)
      matiere.moyenne = resultat.moyenne
    }
    setMatieres(liste)
  }

  useEffect(() => {
    charger().catch((e) => setErreur(e.message))
  }, [])

  async function executer(action) {
    setErreur('')
    try {
      await action()
      await charger()
    } catch (e) {
      setErreur(e.message)
    }
  }

  function enregistrer(event) {
    event.preventDefault()
    const matiere = { nom: formulaire.nom, coefficient: Number(formulaire.coefficient) }
    executer(async () => {
      if (formulaire.id) await api(`/matieres/${formulaire.id}`, 'PUT', matiere)
      else await api('/matieres', 'POST', matiere)
      setFormulaire(vide)
    })
  }

  function supprimer(matiere) {
    if (confirm(`Supprimer ${matiere.nom} et ses notes ?`)) {
      executer(() => api(`/matieres/${matiere.id}`, 'DELETE'))
    }
  }

  const changer = (event) => setFormulaire({ ...formulaire, [event.target.name]: event.target.value })

  return (
    <>
      <form onSubmit={enregistrer}>
        <input name="nom" placeholder="Nom de la matière" value={formulaire.nom} onChange={changer} required />
        <label>
          Coefficient{' '}
          <input name="coefficient" type="number" min="0.5" max="10" step="0.5"
            value={formulaire.coefficient} onChange={changer} required />
        </label>
        <button>{formulaire.id ? 'Enregistrer' : 'Ajouter'}</button>
        {formulaire.id && <button type="button" onClick={() => setFormulaire(vide)}>Annuler</button>}
      </form>
      {erreur && <p className="erreur">{erreur}</p>}
      <table>
        <thead>
          <tr><th>Matière</th><th>Coefficient</th><th>Moyenne</th><th>Actions</th></tr>
        </thead>
        <tbody>
          {matieres.map((m) => (
            <tr key={m.id}>
              <td>{m.nom}</td>
              <td>{m.coefficient}</td>
              <td>{m.moyenne ?? '-'}</td>
              <td>
                <button onClick={() => setFormulaire(m)}>Modifier</button>
                <button onClick={() => supprimer(m)}>Supprimer</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </>
  )
}
