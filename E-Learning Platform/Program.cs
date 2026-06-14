using System;
using System.Collections.Generic;

// Base Class
class Course
{
    public int CourseID { get; set; }
    public string CourseTitle { get; set; }
    public int Duration { get; set; } // in hours
    public double CourseFee { get; set; }

    // Constructor
    public Course(int courseID, string courseTitle, int duration, double courseFee)
    {
        CourseID = courseID;
        CourseTitle = courseTitle;
        Duration = duration;
        CourseFee = courseFee;
    }

    // Virtual Method
    public virtual void DisplayCourseDetails()
    {
        Console.WriteLine("Course ID      : " + CourseID);
        Console.WriteLine("Course Title   : " + CourseTitle);
        Console.WriteLine("Duration       : " + Duration + " Hours");
        Console.WriteLine("Course Fee     : ₹" + CourseFee);
    }
}

// Derived Class - Programming Course
class ProgrammingCourse : Course
{
    public string ProgrammingLanguage { get; set; }

    public ProgrammingCourse(int courseID, string courseTitle,
                             int duration, double courseFee,
                             string programmingLanguage)
        : base(courseID, courseTitle, duration, courseFee)
    {
        ProgrammingLanguage = programmingLanguage;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine("\n===== Programming Course =====");
        base.DisplayCourseDetails();
        Console.WriteLine("Programming Language : " + ProgrammingLanguage);
    }
}

// Derived Class - Language Course
class LanguageCourse : Course
{
    public string LanguageName { get; set; }

    public LanguageCourse(int courseID, string courseTitle,
                          int duration, double courseFee,
                          string languageName)
        : base(courseID, courseTitle, duration, courseFee)
    {
        LanguageName = languageName;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine("\n===== Language Course =====");
        base.DisplayCourseDetails();
        Console.WriteLine("Language Name  : " + LanguageName);
    }
}

// Derived Class - Design Course
class DesignCourse : Course
{
    public string DesignTool { get; set; }

    public DesignCourse(int courseID, string courseTitle,
                        int duration, double courseFee,
                        string designTool)
        : base(courseID, courseTitle, duration, courseFee)
    {
        DesignTool = designTool;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine("\n===== Design Course =====");
        base.DisplayCourseDetails();
        Console.WriteLine("Design Tool    : " + DesignTool);
    }
}

// Main Class
class Program
{
    static void Main(string[] args)
    {
        // Collection using Base Class Reference
        List<Course> courses = new List<Course>();

        // Programming Courses
        courses.Add(new ProgrammingCourse(
            101, "C# Fundamentals", 40, 5000, "C#"));

        courses.Add(new ProgrammingCourse(
            102, "Python Programming", 45, 5500, "Python"));

        // Language Courses
        courses.Add(new LanguageCourse(
            201, "Spoken English", 30, 3000, "English"));

        courses.Add(new LanguageCourse(
            202, "German Basics", 35, 4500, "German"));

        // Design Courses
        courses.Add(new DesignCourse(
            301, "UI/UX Design", 50, 6000, "Figma"));

        courses.Add(new DesignCourse(
            302, "Graphic Design", 40, 5000, "Adobe Photoshop"));

        // Display All Course Details
        Console.WriteLine("===== E-Learning Platform Management System =====");

        foreach (Course course in courses)
        {
            course.DisplayCourseDetails();
            Console.WriteLine("-----------------------------------");
        }

        Console.ReadLine();
    }
}