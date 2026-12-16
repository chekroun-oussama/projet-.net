using HelloApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Etudiant>().HasIndex(e => e.Matricule).IsUnique();
        modelBuilder.Entity<Matiere>().HasIndex(m => m.Nom).IsUnique();

        // Supprimer un étudiant ou une matière supprime aussi ses notes
        modelBuilder.Entity<Note>().HasOne<Etudiant>().WithMany().HasForeignKey(n => n.EtudiantId);
        modelBuilder.Entity<Note>().HasOne<Matiere>().WithMany().HasForeignKey(n => n.MatiereId);
    }
}
