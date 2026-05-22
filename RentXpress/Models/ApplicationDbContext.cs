using Microsoft.EntityFrameworkCore;

namespace RentXpress.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Voiture> Voitures { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Caution> Cautions { get; set; }
        public DbSet<Penalite> Penalites { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Avis> Avis { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }

    }
}