using Knowledge_Academy.Migrations;
using Microsoft.EntityFrameworkCore;
namespace test1;

class Program
{
  static void Main(string[] args)
  {
    using var context = new ApplicationdbContext();
    var course=context.Courses.Find(2);
    var Student=context.StudentCourses.Find(1,1);
    var StudentCourses=context.StudentCourses.Find(5,2);
    var Trainer=context.Trainers.ToList();
    var Course=context.Courses.ToList();


    //  اضافه مدربين 
    // context.Trainers.AddRange(
    //  new Trainer { Name = "Manar", Email = "manar123@gmail.com" },
    //  new Trainer { Name = "Ali", Email = "Ali@gmail.com" }
    // );

    //  اضافه كورسات 

    // context.Courses.AddRange(
    //   new Course { Title = "C#", Price = 250, Hours = 40, TrainerId = 1 },
    //   new Course { Title = "Database", Price = 200, Hours = 30, TrainerId = 2 },
    //   new Course { Title = "Full Stack", Price = 900, Hours = 100, TrainerId = 1 },
    //   new Course { Title = "Python", Price = 400, Hours = 90, TrainerId = 2 }
    // );

    // اضافه الطلاي 

    // context.Students.AddRange(
    // new Student { Name = "Manar", Age = 21 },
    // new Student { Name = "Ahmad", Age = 24 },
    // new Student { Name = "Sara", Age = 19 }
    //    );


    // context.StudentCourses.AddRange(
    //   new StudentCourses {CourseId=1,StudentId=1,EnrollmentDate=new DateOnly(2026, 1, 10)},
    //   new StudentCourses {CourseId=2,StudentId=1,EnrollmentDate=new DateOnly(2025, 6,4)},
    //   new StudentCourses {CourseId=3,StudentId=2,EnrollmentDate=new DateOnly(2024, 1, 10)},
    //   new StudentCourses {CourseId=5,StudentId=2,EnrollmentDate=new DateOnly(2026, 1, 1)},
    //   new StudentCourses {CourseId=4,StudentId=3,EnrollmentDate=new DateOnly(2023, 11, 11)}
    // );


    //  course.Price += course.Price * 0.20m;
    //  Student.Grade=80m;

    //  context.StudentCourses.Remove(StudentCourses);
     
    
     var courseresult=Course.Where(C=>C.Price >200);

     foreach(var courses in courseresult)
    {
      Console.WriteLine($"Name :{courses.Title}");
    }
    
      

   context.SaveChanges();
  }
}
