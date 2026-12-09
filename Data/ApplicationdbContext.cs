
using Microsoft.EntityFrameworkCore;

internal class ApplicationdbContext:DbContext
{


   public DbSet<Trainer>Trainers{get;set;}
   public DbSet<Course>Courses{get;set; }
   public DbSet<Student> Students {get;set;}

   public DbSet<StudentCourses> StudentCourses {get;set;}
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer("Server=.;Database=KnowledgeAcademy;Trusted_Connection=True;TrustServerCertificate=True;");
    }

   
}