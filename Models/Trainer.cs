
using System.ComponentModel.DataAnnotations;

internal class Trainer
{
    
  public int Id {get;set;}
  public string Name {get;set;}
  [EmailAddress]
  public string Email {get;set;}

}