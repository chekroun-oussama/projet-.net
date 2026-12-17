import { useEffect, useState } from 'react'
import { api } from '../api'
import Pagination, { TAILLE_PAGE } from '../Pagination'

export default function Classement() {
  const [resultat, setResultat] = useState(null)
  const [page, setPage] = useState(1)
  const [promotion, setPromotion] = useState(null)
  const [detail, setDetail] = useState(null)
  const [erreur, setErreur] = useState('')

  useEffect(() => {
    api('/promotion/moyenne').then((r) => setPromotion(r.moyenne)).catch((e) => setErreur(e.message))
  }, [])

  // Les rangs sont calculés sur toute la promotion, puis l'API renvoie une page
  useEffect(() => {
    api(`/classement?page=${page}&taille=${TAILLE_PAGE}`).then(setResultat).catch((e) => setErreur(e.message))
  }, [page])

  async function voirDetail(ligne) {
    try {
      const resultat = await api(`/etudiants/${ligne.etudiantId}/moyenne`)
      setDetail({ ...ligne, matieres: resultat.parMatiere })
    } catch (e) {
      setErreur(e.message)
    }
  }

  return (
    <>
      {erreur && <p className="erreur">{erreur}</p>}
      <p>Moyenne de la promotion : <strong>{promotion ?? '-'}</strong></p>
      <table>
        <thead>
          <tr><th>Rang</th><th>Nom</th><th>Prénom</th><th>Moyenne</th><th></th></tr>
        </thead>
        <tbody>
          {(resultat?.elements ?? []).map((l) => (
            <tr key={l.etudiantId}>
              <td>{l.rang}</td>
              <td>{l.nom}</td>
              <td>{l.prenom}</td>
              <td>{l.moyenne}</td>
              <td><button onClick={() => voirDetail(l)}>Détail</button></td>
            </tr>
          ))}
        </tbody>
      </table>
      <Pagination resultat={resultat} onChange={setPage} />
      {detail && (
        <>
          <h3>{detail.prenom} {detail.nom}</h3>
          <ul>
            {detail.matieres.map((m) => (
              <li key={m.matiereId}>{m.matiere} (coefficient {m.coefficient}) : {m.moyenne.toFixed(2)}</li>
            ))}
          </ul>
        </>
      )}
    </>
  )
}
