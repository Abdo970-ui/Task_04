namespace BounsTask
{
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public bool Enroll(Course course)
        {

            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                    return false;
            }

            Courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            return $"ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {Courses.Count}";
        }
    }

    class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public string PrintDetails()
        {
            return $"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }
    }

    class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public string PrintDetails()
        {
            string instructorName = Instructor != null ? Instructor.Name : "No Instructor";
            return $"ID: {CourseId}, Title: {Title}, Instructor: {instructorName}";
        }
    }

    class StudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Instructor> Instructors { get; set; } = new List<Instructor>();

        public void AddStudent(Student student) => Students.Add(student);
        public void AddCourse(Course course) => Courses.Add(course);
        public void AddInstructor(Instructor instructor) => Instructors.Add(instructor);

        public Student FindStudentById(int id)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == id)
                    return Students[i];
            }
            return null;
        }

        public Course FindCourseById(int id)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == id)
                    return Courses[i];
            }
            return null;
        }

        public Instructor FindInstructorById(int id)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == id)
                    return Instructors[i];
            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudentById(studentId);
            Course course = FindCourseById(courseId);

            if (student == null || course == null)
                return false;

            return student.Enroll(course);
        }

        public void PrintAllStudents()
        {
            for (int i = 0; i < Students.Count; i++)
                Console.WriteLine(Students[i].PrintDetails());
        }

        public void PrintAllCourses()
        {
            for (int i = 0; i < Courses.Count; i++)
                Console.WriteLine(Courses[i].PrintDetails());
        }

        public void PrintAllInstructors()
        {
            for (int i = 0; i < Instructors.Count; i++)
                Console.WriteLine(Instructors[i].PrintDetails());
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();

            while (true)
            {
                Console.WriteLine("\n1.Add Student");
                Console.WriteLine("2.Add Instructor");
                Console.WriteLine("3.Add Course");
                Console.WriteLine("4.Enroll student in course");
                Console.WriteLine("5.Show all students");
                Console.WriteLine("6.Show all courses");
                Console.WriteLine("7.Show all instructors");
                Console.WriteLine("8.Exit");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Student ID: ");
                        int sid = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Name: ");
                        string sname = Console.ReadLine();
                        Console.Write("Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        manager.AddStudent(new Student { StudentId = sid, Name = sname, Age = age });
                        break;

                    case 2:
                        Console.Write("Instructor ID: ");
                        int iid = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Name: ");
                        string iname = Console.ReadLine();
                        Console.Write("Specialization: ");
                        string spec = Console.ReadLine();

                        manager.AddInstructor(new Instructor
                        {
                            InstructorId = iid,
                            Name = iname,
                            Specialization = spec
                        });
                        break;

                    case 3:
                        Console.Write("Course ID: ");
                        int cid = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Instructor ID: ");
                        int instId = Convert.ToInt32(Console.ReadLine());

                        Instructor inst = manager.FindInstructorById(instId);
                        if (inst == null)
                        {
                            Console.WriteLine("Instructor not found");
                            break;
                        }

                        manager.AddCourse(new Course
                        {
                            CourseId = cid,
                            Title = title,
                            Instructor = inst
                        });
                        break;

                    case 4:
                        Console.Write("Student ID: ");
                        int esid = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Course ID: ");
                        int ecid = Convert.ToInt32(Console.ReadLine());

                        if (manager.EnrollStudentInCourse(esid, ecid))
                            Console.WriteLine("Student enrolled successfully");
                        else
                            Console.WriteLine("Enrollment failed");
                        break;

                    case 5:
                        manager.PrintAllStudents();
                        break;

                    case 6:
                        manager.PrintAllCourses();
                        break;

                    case 7:
                        manager.PrintAllInstructors();
                        break;

                    case 8:
                        return;
                }
            }
        }
    }
}
