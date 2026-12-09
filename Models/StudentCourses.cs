
using Microsoft.EntityFrameworkCore;

[PrimaryKey(nameof(CourseId),nameof(StudentId))]
internal class StudentCourses
{
    
    public int  CourseId {get;set;}
    public Course Course {get;set;}
    public int StudentId {get;set;}
    public Student Student {get;set;}
    public DateOnly EnrollmentDate {get;set;}
    public decimal? Grade {get;set;}
}