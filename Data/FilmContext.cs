using Bil122_Lab_Odevi.Models;
using Microsoft.EntityFrameworkCore;

namespace Bil122_Lab_Odevi.Data
{
    public class FilmContext : DbContext
    {
        public FilmContext(DbContextOptions<FilmContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; }
    }
}