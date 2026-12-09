using System.ComponentModel.DataAnnotations.Schema;
internal class Student
{
  public int Id {get;set;}
  [Column(TypeName ="varchar(30)")]
  public string Name {get;set;}

  public int Age {get;set;}
  
  public List<StudentCourses> studentCourses {get;set;}
 
    
}