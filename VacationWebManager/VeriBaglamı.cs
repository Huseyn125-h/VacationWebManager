using Microsoft.EntityFrameworkCore;
using VacationWebManager.Models;

namespace VacationWebManager
{
    public class VeriBaglami : DbContext
    {
        public VeriBaglami(DbContextOptions<VeriBaglami> options) : base(options) { }
        public DbSet<Isci> Isciler { get; set; }
    }
}