namespace HomeWork5Entities.Context;

using HomeWork5Entities.Entites;
using Microsoft.EntityFrameworkCore;
class CourseDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CourseDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False");
        base.OnConfiguring(optionsBuilder);
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Room> Rooms { get; set; }   


}
