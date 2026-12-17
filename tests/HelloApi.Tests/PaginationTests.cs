using HelloApi.Endpoints;

namespace HelloApi.Tests;

public class PaginationTests
{
    private readonly List<int> nombres = Enumerable.Range(1, 25).ToList();

    [Fact]
    public void Premiere_page_contient_les_dix_premiers()
    {
        var page = Pagination.Paginer(nombres, 1, 10);

        Assert.Equal(Enumerable.Range(1, 10), page.Elements);
        Assert.Equal(25, page.Total);
        Assert.Equal(3, page.NombrePages);
    }

    [Fact]
    public void Derniere_page_contient_le_reste()
    {
        Assert.Equal([21, 22, 23, 24, 25], Pagination.Paginer(nombres, 3, 10).Elements);
    }

    [Fact]
    public void Page_au_dela_de_la_fin_est_vide()
    {
        Assert.Empty(Pagination.Paginer(nombres, 4, 10).Elements);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void Parametres_invalides_sont_refuses(int page, int taille)
    {
        Assert.NotNull(Pagination.Erreur(page, taille));
    }
}
