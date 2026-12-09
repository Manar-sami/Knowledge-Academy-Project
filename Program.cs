using Knowledge_Academy.Migrations;
using Microsoft.EntityFrameworkCore;
namespace Knowledge_Academy;

class Program
{
  static void Main(string[] args)
  {
    using var context = new ApplicationdbContext();
    var course = context.Courses.Find(2);
    var Student = context.StudentCourses.Find(1, 1);
    var student2=context.Students.Find(1);
    var StudentCourses = context.StudentCourses.Find(5, 2);
    var Trainer = context.Trainers.ToList();
    var Course = context.Courses.ToList();
    var students = context.Students.ToList();
    var studentcourse = context.StudentCourses.ToList();


    //  اضافه مدربين 
    context.Trainers.AddRange(
     new Trainer { Name = "Manar", Email = "manar123@gmail.com" },
     new Trainer { Name = "Ali", Email = "Ali@gmail.com" }
    );

    //  اضافه كورسات 

    context.Courses.AddRange(
      new Course { Title = "C#", Price = 250, Hours = 40, TrainerId = 1 },
      new Course { Title = "Database", Price = 200, Hours = 30, TrainerId = 2 },
      new Course { Title = "Full Stack", Price = 900, Hours = 100, TrainerId = 1 },
      new Course { Title = "Python", Price = 400, Hours = 90, TrainerId = 2 }
    );

    // اضافه الطلاي 

    context.Students.AddRange(
    new Student { Name = "Manar", Age = 21 },
    new Student { Name = "Ahmad", Age = 24 },
    new Student { Name = "Sara", Age = 19 }
       );


    context.StudentCourses.AddRange(
      new StudentCourses {CourseId=1,StudentId=1,EnrollmentDate=new DateOnly(2026, 1, 10)},
      new StudentCourses {CourseId=2,StudentId=1,EnrollmentDate=new DateOnly(2025, 6,4)},
      new StudentCourses {CourseId=3,StudentId=2,EnrollmentDate=new DateOnly(2024, 1, 10)},
      new StudentCourses {CourseId=5,StudentId=2,EnrollmentDate=new DateOnly(2026, 1, 1)},
      new StudentCourses {CourseId=4,StudentId=3,EnrollmentDate=new DateOnly(2023, 11, 11)}
    );

    //  تحديث البيانات 
     course.Price += course.Price * 0.20m;
     Student.Grade=80m;

    //  حذف تسجيل طالب 
     context.StudentCourses.Remove(StudentCourses);
     context.Students.Remove(student2);

   
            // طباعه مدرب مع كورساته 
            foreach(var trainer in Trainer)
    {
      foreach(var cours in Course)
      {
        if(trainer.Id==cours.TrainerId)

        {
          Console.WriteLine($"{cours.Title} /{trainer.Name}");
        }
      }
    }


      //  طباعة الطالب مع الكورسات المسجل فيها وتاريخ التسجيل

             foreach(var student in students)
    {
      foreach(var studentcours in studentcourse )
      {
        if(student.Id==studentcours.StudentId)

        {
          Console.WriteLine($"Name:{student.Name}-----CourseTitle: {studentcours.Course.Title}-------EnrollmentDate:{studentcours.EnrollmentDate}");
        }
      }
    }





    var courseresult = Course.Where(C => C.Price > 200);
    var coursesByHours = Course.OrderBy(C => C.Hours);

     foreach(var courses in courseresult)
    {
      Console.WriteLine($"Title :{courses.Title}");
    }

    foreach(var courses in coursesByHours)
    {
      Console.WriteLine($"Name :{courses.Title}--------- Hours:{courses.Hours}");
    }


    var Studentname=context.Students.ToList()
    .Where(Stu=>Stu.Age <25)
    .OrderBy(S=>S.Name)
    .Select(S=>S.Name);


       foreach(var student in Studentname)
    {
      Console.WriteLine($"Name :{student}");
    }


    var trainercourse = Trainer.Where(T => T.Id == 1);


    foreach (var trainers in trainercourse)
    {
      foreach (var courses in Course)
      {
        if (trainers.Id == courses.TrainerId)
        {
          Console.WriteLine($"{courses.Title}");
        }
      }
    }



    context.SaveChanges();
  }
}
