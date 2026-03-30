using System;

namespace lesson_9_Dopper.Domain.models;

public class Mentor
{
    public int MentorId { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public string Specialization { get; set; }
}
