using System;

namespace lesson_9_Dopper.Domain.models;

public class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public int DurationWeeks { get; set; }
}
