// Nombre de lignes affichées par page
export const TAILLE_PAGE = 10

// Boutons Précédent / Suivant sous un tableau (cachés s'il n'y a qu'une page)
export default function Pagination({ resultat, onChange }) {
  if (!resultat || resultat.nombrePages <= 1) return null

  const { page, nombrePages, total } = resultat
  return (
    <div className="pagination">
      <button disabled={page <= 1} onClick={() => onChange(page - 1)}>‹ Précédent</button>
      <span>Page {page} sur {nombrePages} · {total} au total</span>
      <button disabled={page >= nombrePages} onClick={() => onChange(page + 1)}>Suivant ›</button>
    </div>
  )
}
