internal class Course
{
    public int Id {get;set;}
    public string Title {get;set;}

    public  decimal Price {get;set;}

    public int Hours {get;set;} 

    public Trainer trainer {get;set;}
      public List<StudentCourses> studentCourses {get;set;}


}