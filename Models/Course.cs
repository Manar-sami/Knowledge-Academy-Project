using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

internal class Course
{
    public int Id {get;set;}
    [Column(TypeName ="varchar(60)")]
    public string Title {get;set;}
      
      [Precision(5,2)]
    public  decimal Price {get;set;}

    public int Hours {get;set;} 
   
   public int TrainerId { get; set; }
    public Trainer Trainer {get;set;}
      public List<StudentCourses> studentCourses {get;set;}


}