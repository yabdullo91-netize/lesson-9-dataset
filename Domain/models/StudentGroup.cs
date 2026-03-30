using System;

namespace lesson_9_Dopper.Domain.models;

public class StudentGroup
{
    public int StudentGroupId { get; set; }

    public int StudentId { get; set; }

    public int GroupId { get; set; }

    public string Status { get; set; }
}
