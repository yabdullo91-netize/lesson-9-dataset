using System;
using Dapper;
using lesson_9_Dopper.data;
using lesson_9_Dopper.Domain.models;

namespace lesson_9_Dopper.Infractuture.Service;

public class StudentService
{
    ApplicationDBcontext context = new ApplicationDBcontext();
    public void AddStudent(Student student)
    {
        using var connection = context.Connect();
        connection.Open();
        string sql = @"insert into Students
                       (FullName, Email, Phone, EnrollmentDate)
                       values
                       (@FullName, @Email, @Phone, @EnrollmentDate)";

        connection.Execute(sql, student);
    }

    public List<Student> GetStudents()
    {
        using var connection = context.Connect();

        string sql = "select * from Students";

        return connection.Query<Student>(sql).ToList();
    }

    public Student GetStudentById(int id)
    {
        using var connection = context.Connect();

        string sql = "select * from Students where StudentId=@id";

        return connection.QueryFirstOrDefault<Student>(sql, new { id })!;
    }

    public void UpdateStudent(Student student)
    {
        using var connection = context.Connect();

        string sql = @"update Students
                       set FullName=@FullName,
                           Email=@Email,
                           Phone=@Phone
                       where StudentId=@StudentId";

        connection.Execute(sql, student);
    }

    public void DeleteStudent(int id)
    {
        using var connection = context.Connect();

        string sql = "delete from Students where StudentId=@id";

        connection.Execute(sql, new { id });
    }
}
