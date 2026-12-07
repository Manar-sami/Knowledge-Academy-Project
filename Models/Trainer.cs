
using System.ComponentModel.DataAnnotations;
using Knowledge_Academy.Migrations;

internal class Trainer
{
    
  public int Id {get;set;}
  public string Name {get;set;}
  [EmailAddress]
  public string Email {get;set;}
  
  public List<Course> Courses {get;set;}

}