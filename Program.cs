
using lesson_9_Dopper.Domain.models;
using lesson_9_Dopper.Infractuture.Service;

StudentService studentService = new StudentService();

Student students=new Student()
{
  FullName="ali",
  Email="ali2211@gmail",
  Phone="+992004048769",
  EnrollmentDate=DateTime.Now,
};

studentService.AddStudent(students);