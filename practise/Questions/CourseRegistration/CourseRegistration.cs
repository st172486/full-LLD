using System;

namespace CourseRegistration;

public class Student {
    public int Id {get;}
    public string Name {get;}
    public string Email {get;}

    public Student(int _id,string _name,string _email){
         Id = _id;
         Name = _name;
         Email = _email;
    }
}

public class Course {
    public int Id {get;}
    public string CourseName {get;}
    public string CourseInstructor {get;}
    public int MaxCapacity {get; private set;}

    private readonly object lockObject = new ();

    public Course(int _id,string _courseName,string _courseInstructor,int _maxCapacity){
          Id = _id;
          CourseName = _courseName;
          CourseInstructor = _courseInstructor;
          MaxCapacity = _maxCapacity;
    }

    public void UpdateMaxCapacity(){
        MaxCapacity = MaxCapacity - 1;
    }
}

public class Registration {
     public Guid Id {get;}
     public Student Student {get;}
     public Course Course {get;}

     public Registration(Student _student, Course _course){
         Id = Guid.NewGuid();
         Student = _student;
         Course = _course;
     }
}


public class CourseRegistrationSystem {
    private readonly List<Course> _course;
    private readonly List<Student> _student;
    private List<Registration> registrations = new ();

    public CourseRegistrationSystem(List<Course> course, List<Student> student) {
         _course = course;
         _student = student;
    }

    public void ShowCourseDetails(){
        foreach(var item in _course){
            Console.WriteLine(course);
            Console.WriteLine("/n");
        }
    }

    public void Register(int studentId,int courseId){
        // check of both course and student Id exist

        var student = _student.FirstOrDefault(s => s.Id == studentId);
        if(student == null){
            Console.WriteLine("No student available with this Id");
            return;
        }

        var course = _course.FirstOrDefault(c => s.Id == courseId);
        if(course == null){
            Console.WriteLine("No course available with this Id");
            return;
        }

        lock(course.lockObject){
            if(course.MaxCapacity > 0) {
                var registration = new Registration(student,course);
                registrations.Add(registration);
                course.UpdateMaxCapacity();
            }
        }
    }
}