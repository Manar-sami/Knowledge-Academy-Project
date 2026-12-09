
using System.ComponentModel.DataAnnotations;
using Knowledge_Academy.Migrations;
using System.ComponentModel.DataAnnotations.Schema;
internal class Trainer
{
    
  public int Id {get;set;}
  [Required]
[Column(TypeName ="varchar(100)")]
  public string Name {get;set;}
  [EmailAddress]
  [Required]
  public string Email {get;set;}
  
  public List<Course> Courses {get;set;}

}