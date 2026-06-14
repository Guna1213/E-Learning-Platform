# E-Learning Platform Management System

## Overview

The E-Learning Platform Management System is a console-based application developed in C# using Object-Oriented Programming (OOP) principles. The system is designed to manage different categories of courses offered by an educational organization, including Programming Courses, Language Courses, and Design Courses.

This project demonstrates the implementation of key OOP concepts such as Inheritance, Encapsulation, Polymorphism, Method Overriding, and Constructor Chaining.

---

## Features

* Manage multiple course categories
* Store common course details:

  * Course ID
  * Course Title
  * Duration (Hours)
  * Course Fee
* Handle course-specific information:

  * Programming Language
  * Language Name
  * Design Tool
* Display complete course details dynamically
* Demonstrate runtime polymorphism using base class references
* Utilize constructor chaining with the `base` keyword

---

## Technologies Used

* C#
* .NET
* Object-Oriented Programming (OOP)

---

## Class Structure

### Base Class

**Course**

* CourseID
* CourseTitle
* Duration
* CourseFee
* DisplayCourseDetails()

### Derived Classes

#### ProgrammingCourse

* ProgrammingLanguage

#### LanguageCourse

* LanguageName

#### DesignCourse

* DesignTool

---

## OOP Concepts Implemented

### Encapsulation

Properties are used to protect and manage course data.

### Inheritance

`ProgrammingCourse`, `LanguageCourse`, and `DesignCourse` inherit from the `Course` class.

### Polymorphism

All course objects are stored in a `List<Course>` and accessed through base class references.

### Method Overriding

Each derived class overrides the `DisplayCourseDetails()` method to display course-specific information.

### Constructor Chaining

Derived class constructors invoke the base class constructor using the `base` keyword.

---

## Sample Course Categories

### Programming Courses

* C# Fundamentals
* Python Programming

### Language Courses

* Spoken English
* German Basics

### Design Courses

* UI/UX Design
* Graphic Design

---

## Learning Outcomes

Through this project, the following concepts are practiced:

* Class and Object Creation
* Inheritance
* Encapsulation
* Runtime Polymorphism
* Method Overriding
* Constructor Chaining
* Collection Handling using List<T>

---

## How to Run

1. Clone the repository:

   ```bash
   git clone https://github.com/your-username/E-Learning-Platform-Management-System.git
   ```

2. Open the project in Visual Studio.

3. Build and run the application.

4. View the details of all available courses in the console output.

---

## Author

Guna D

B.Tech-AI&DS

Karpagam College of Engineering

---

## License

This project is developed for educational and learning purposes.
