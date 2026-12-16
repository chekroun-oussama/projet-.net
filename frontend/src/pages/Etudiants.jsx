import { useEffect, useState } from 'react'
import { api } from '../api'

const vide = { matricule: '', nom: '', prenom: '' }

export default function Etudiants() {
  const [etudiants, setEtudiants] = useState([])
  const [formulaire, setFormulaire] = useState(vide)
  const [erreur, setErreur] = useState('')

  const charger = () => api('/etudiants').then(setEtudiants).catch((e) => setErreur(e.message))

  useEffect(() => {
    charger()
  }, [])

  // Exécute une action puis recharge la liste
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
    executer(async () => {
      // Avec un id on modifie, sans id on ajoute
      if (formulaire.id) await api(`/etudiants/${formulaire.id}`, 'PUT', formulaire)
      else await api('/etudiants', 'POST', formulaire)
      setFormulaire(vide)
    })
  }

  function supprimer(etudiant) {
    if (confirm(`Supprimer ${etudiant.prenom} ${etudiant.nom} et ses notes ?`)) {
      executer(() => api(`/etudiants/${etudiant.id}`, 'DELETE'))
    }
  }

  const changer = (event) => setFormulaire({ ...formulaire, [event.target.name]: event.target.value })

  return (
    <>
      <form onSubmit={enregistrer}>
        <input name="matricule" placeholder="Matricule" value={formulaire.matricule} onChange={changer} required />
        <input name="nom" placeholder="Nom" value={formulaire.nom} onChange={changer} required />
        <input name="prenom" placeholder="Prénom" value={formulaire.prenom} onChange={changer} required />
        <button>{formulaire.id ? 'Enregistrer' : 'Ajouter'}</button>
        {formulaire.id && <button type="button" onClick={() => setFormulaire(vide)}>Annuler</button>}
      </form>
      {erreur && <p className="erreur">{erreur}</p>}
      <table>
        <thead>
          <tr><th>Matricule</th><th>Nom</th><th>Prénom</th><th>Actions</th></tr>
        </thead>
        <tbody>
          {etudiants.map((e) => (
            <tr key={e.id}>
              <td>{e.matricule}</td>
              <td>{e.nom}</td>
              <td>{e.prenom}</td>
              <td>
                <button onClick={() => setFormulaire(e)}>Modifier</button>
                <button onClick={() => supprimer(e)}>Supprimer</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </>
  )
}
