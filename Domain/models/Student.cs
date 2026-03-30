using System;

namespace lesson_9_Dopper.Domain.models;

public class Student
{
     public int StudentId { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public DateTime EnrollmentDate { get; set; }
}
