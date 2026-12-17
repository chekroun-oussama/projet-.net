import { useEffect, useState } from 'react'
import { api } from '../api'
import Pagination, { TAILLE_PAGE } from '../Pagination'

const vide = { nom: '', coefficient: 1 }

export default function Matieres() {
  const [resultat, setResultat] = useState(null)
  const [page, setPage] = useState(1)
  const [formulaire, setFormulaire] = useState(vide)
  const [erreur, setErreur] = useState('')

  // Charge une page de matières avec la moyenne de chacune
  async function charger(numero = page) {
    const reponse = await api(`/matieres?page=${numero}&taille=${TAILLE_PAGE}`)
    // Page devenue vide après une suppression : revenir à la précédente
    if (reponse.elements.length === 0 && numero > 1) return setPage(numero - 1)
    for (const matiere of reponse.elements) {
      const moyenne = await api(`/matieres/${matiere.id}/moyenne`)
      matiere.moyenne = moyenne.moyenne
    }
    setResultat(reponse)
  }

  useEffect(() => {
    charger(page).catch((e) => setErreur(e.message))
  }, [page])

  const matieres = resultat?.elements ?? []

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
      <Pagination resultat={resultat} onChange={setPage} />
    </>
  )
}
