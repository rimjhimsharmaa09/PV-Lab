#: property PublishAot=false
using System;
using System.Reflection.Metadata.Ecma335;
class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        //Query 1 to 6 
        studentService.FilterData();

        //Query 7 
        // var result = studentService.Pagination();

        // Query 8
        // var result = studentService.SafeSingleTimeRetrival();

        // Query 9
        // var result = studentService.UniqueIDLookUp();

        // Query 10
        // var result = studentService.CheckingConditions();

        // Query 11
        // var result = studentService.BasicAggrigations();

        // Query 12
        // var result = studentService.RemoveDuplicates();

        // Query 13
        // var result = studentService.GroupingData();

        // Query 14
        // var result = studentService.InnerJoin();

        //Query 15
         var result = studentService.FlattingNestedCollections();


    }
}

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);
    public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
    public record StudentCourse(string StudentName, string CourseName);


    public List<Student> GetStudents()
    {

        // List can be given in this way also
        // return
        // {
        //     new(1, "Aarav",   "CS",   20, 8.9),
        //     new(2, "Priya",   "CS",   21, 9.4),
        //     new(3, "Rohan",   "ECE",  22, 7.2),
        //     new(4, "Ananya",  "MECH", 20, 8.1),
        //     new(5, "Vikram",  "CS",   23, 6.5),
        //     new(6, "Neha",    "ECE",  21, 8.9),
        //     new(7, "Kabir",   "MECH", 22, 7.8)
        // };

                // OR

        return new List<Student>
        {
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        };
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    public List<Student> FilterData()
    {
        var students = GetStudents();
        // var students = Student.First();

        // Query 1 - Filter 
        // Goal - Find all Computer Science Students
        // var csStudents = students.Where(s => s.Department == "CS");

        // Query 2
        // var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);

        // Query 3
        // var names = students.Select(s => s.Name);
        // return csStudents.ToList();

        // Query 4
        // var summaries = students.Select(s => new
        // {
        //     FullName = s.Name.ToUpper(),
        //     IsHonors = s.GPA >= 8.5
        // }).ToList();
        // return new List<Student>();

        // Query 5 and 6
        var sortedByDept = students.OrderBy(s => s.Department)
                                            .ThenByDescending(s => s.GPA);

        return new List<Student>();
    }

    /// <summary>
    /// Query 7 - Pagination - Skip and Take
    /// </summary>
    /// <returns>List of students</returns>
    public List<Student> Pagination()
    {
        var students = GetStudents();

        return [.. students.OrderByDescending(s => s.GPA)  //[.. means spread operator - used instead of ToList()
                       .Skip(1)
                       .Take(2)];
    }

    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    public Student? SafeSingleTimeRetrival()
    {   
        var students = GetStudents();
        // Returns null instead of throwing InvalidOperationException (unlike .First())
        return students.FirstOrDefault<Student>(
            s => s.Department == "CIVIL");
    }

    /// <summary>
    /// Query 9 - Unique ID LookUp - SingleOrDefault
    /// </summary>
    /// <returns></returns>
    public Student? UniqueIDLookUp()
    {
        var students = GetStudents();
        return students.SingleOrDefault(s => s.Id == 2);
    }

    ///<summary>
    /// Query 10 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
        bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

        return (hasLowGpa, isAllAreAdults);
    }

    /// <summary>
    /// Query 11 - Basic Aggregations (Count, Average, Max, Min)
    /// </summary>
    /// <returns>Tuple values</returns>
    public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggrigations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");
        double avgGpa = students.Average(s => s.GPA);
        double highestGpa = students.Max(s => s.GPA);

        return (csCount, avgGpa, highestGpa);
    }

    /// <summary>
    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
    /// Goal: List all unique departments offered.
    /// </summary>
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return [.. students.Select(s => s.Department).Distinct()];
        // Or in modern .NET: 
        // return students.DistinctBy(s => s.Department);       
    }

    /// <summary>
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns></returns>
    public List<StudentGroupingData> GroupingData()
    {      
        var students = GetStudents();
        return [.. students.GroupBy(s => s.Department)
                           .Select(group => new StudentGroupingData(
                                group.Key,
                                group.Count(),
                                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
                           ))];
    }
    /// <summary>
    /// Query 14 - Inner Join - join
    /// </summary>
    /// <returns></returns>
    

    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        // return students.Join(
        //         enrollments,
        //         student => student.Id,
        //         enrollment => enrollment.StudentId,
        //         (student, enrollment) => new
        //         {
        //             student.Name,
        //             enrollment.CourseName
        //         }).ToList();

        //OR

        return [.. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    }





    /// <summary>
    /// Query 15 - Flattening Nested Collections (SelectMany)
    /// </summary>
    /// <returns>List of unique string</returns>
    public List<string> FlattingNestedCollections()
    {
        var students = GetStudents();
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

        // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
        return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
    }

}

