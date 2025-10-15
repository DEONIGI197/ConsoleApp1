using System.Collections.Generic;

public class Person
{

    public Person() { }
    public Person(int id, string name, int age, string email)
    {

    }
}

public class Student : Person
{
    public Student(int id, string name, int age, string email)
    {

    }


    public void Enroll(Course course)
    {

    }

    public override string GetInfo()
    {

    }
}


public class Teacher : Person
{

    public Teacher(int id, string name, int age, string email)
    : base(id, name, age, email)
    {

    }

    public void Assigne(Course course)
    {

    }
    public override string GetInfo()
    {

    }
}

public class Course
{


    public Course(int id, string name, string description)
    {

    }

    public string GetInfo()
    {

    }
}

public class UniversityManager
{


    public UniversityManager()
    {

    }
    public void AddStudent(string name, int age, string email)
    {

    }

    public void ShowStudents()
    {


    }
    public void AddTeacher(string name, int age, string email)
    {

    }

    public void ShowTeachers()
    {


    }

    public void AddCourse(string name, string description)
    {

    }

    public void ShowCourses()
    {

    }
    public Student FindStudent(int id)
    {

    }

    public Teacher FindTeacher(int id)
    {

    }

    public Course FindCourse(int id)
    {

    }

    public void EnrollStudentInCourse(int studentId, int courseId)
    {

    }
    public void AssignTeacherToCourse(int teacherId, int courseId)
    {

    }

    public void ShowStudentCourses(int studentId)
    {
        var student = FindStudent(studentId);

    }

    public void ShowCourseStudents(int courseId)
    {
        var course = FindCourse(courseId);

    }
}

class Program
{
    static void Main(string[] args)
    {

    }
}
 