using Microsoft.EntityFrameworkCore;

namespace schoolAPI.Models
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) 
        { 

        }

        public DbSet<School> Schools { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data: trois écoles. La troisième n'a PAS de propriété WebSite dans l'objet de seed.
            modelBuilder.Entity<School>().HasData(
                new
                {
                    Id = 1,
                    Name = "ENISO",
                    Sections = "IA, GTE, EI, GMP",
                    Director = "Najoua Essoukri Ben Amara",
                    Rating = 3.0,
                    WebSite = "https://eniso.rnu.tn/"
                },
                new
                {
                    Id = 2,
                    Name = "École Saint-Exupéry",
                    Sections = "Maternelle, Primaire",
                    Director = "Jean Martin",
                    Rating = 3.9,
                    WebSite = "https://ecole-saint-exupery.example"
                },
                // Troisième école : WebSite volontairement absent (sera inséré comme NULL)
                new
                {
                    Id = 3,
                    Name = "Collège Jules Ferry",
                    Sections = "Collège général",
                    Director = "Anne Leroy",
                    Rating = 4.2
                }
            );
        }
    }
}
