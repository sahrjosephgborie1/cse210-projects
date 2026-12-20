using System.IO;
public class SchoolDatabase
{
    private List<Student> _students;
    private List<Teacher> _teachers;
    private List<Course> _courses;
    public SchoolDatabase()
    {
        _students = new List<Student>();
        _teachers = new List<Teacher>();
        _courses = new List<Course>();

        _courses.Add(new Course("BBIT101", "Iintro to IT", 5));
        _courses.Add(new Course("BBIT102", "Maths", 3));
        _courses.Add(new Course("CSC101", "Introduction to Computing", 3));
        _courses.Add(new Course("CSC102", "Programming Fundamentals", 3));
        _courses.Add(new Course("CSC201", "Data Structure", 3));
    }
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("============Sound Understanding College============");
            Console.WriteLine("Menu Optionts: ");
            Console.WriteLine("         1. Student Registration");
            Console.WriteLine("         2. Teacher Registration");
            Console.WriteLine("         3. Find a Record");
            Console.WriteLine("         4. Save Records");
            Console.WriteLine("         5. Load Records");
            Console.WriteLine("         6. Display Records");
            Console.WriteLine("         7. Delete Records");
            Console.WriteLine("         8. Enroll Student");
            Console.WriteLine("         9. Quit");
            Console.Write("Select a choice from the menu: ");
            // ect to add more option

            int userChoice = int.Parse(Console.ReadLine());

            if (userChoice == 9)
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else if (userChoice == 1)
            {
                AddStudent();
                continue;
            }
            else if (userChoice == 2)
            {
                AddTeacher();
                continue;
            }
            else if (userChoice == 3)
            {
                FindPersonById();
                continue;
            }
            else if (userChoice == 4)
            {
                SaveToFile(); continue;
            }
            else if (userChoice == 5)
            {
                LoadFromFile(); continue;
            }
            else if (userChoice == 6)
            {
                Console.WriteLine("         1. Display All Records");
                Console.WriteLine("         2. Display Student's Record");
                Console.WriteLine("         3. Display Teacher's Record");
                Console.WriteLine("         0. Go to Menu");
                Console.Write("Select a choice from the menu: ");
                int displayChoice = int.Parse(Console.ReadLine());
                if (displayChoice == 1)
                {
                    
                    DisplayAllRecords();
                    continue;
                }
                else if (displayChoice == 2)
                {
                    DisplayStudentRecordsOnly();
                    continue;
                }
                else if (displayChoice == 3)
                {
                    DisplayTeachersRecordsOnly();
                    continue;
                }
                else if (displayChoice == 0)
                {
                    continue;
                }
                else
                {
                    Console.Write("Invalid input!");
                    break;
                }

            }
            else if (userChoice == 7)
            {
                DeleteRecord();
                continue;
            }
            else if (userChoice == 8)
            {
                EnrollStudent();
                continue;
            }
            else
            {
                Console.WriteLine("Invalid input!");
                continue;
            }
        }
    }
    public void EnrollStudent()
    {
        AccesCodeVerification();

        Console.Write("Student Identification Number(ID): ");
        string id = Console.ReadLine();

        Console.WriteLine("Available Courses: ");

        for (int i = 0; i < _courses.Count; i++)
        {
            foreach (Course course2 in _courses)
            {
                // display the available course
                Console.WriteLine($"{i}. {course2.GetDetails()}");
                
            }
        }

        Console.Write("What Course you want to Study: (Choose the numer): ");
        int userCourse = int.Parse(Console.ReadLine());

        Course chosenCoursen = _courses[userCourse - 1];

        Console.WriteLine("Loading! if you did see any info, it means that id is not found!");

        foreach (Student student in _students)
        {
            if (id == student.GetID())
            {
                // Display the student
                Console.WriteLine($"{student.GetDetails()}");

                // Verify
                Console.WriteLine();
                Console.Write("Are you Sure? Yes/No: ");

                string deleteChoices = Console.ReadLine().ToLower();
                if (deleteChoices == "yes" || deleteChoices == "y")
                {
                    DateTime dateTime = new DateTime();
                    dateTime = DateTime.Today;
                    
                    foreach (Course course1 in _courses)
                    {
                        // List<Student> studentslist = course1.GetStudentsList();
                        // studentslist.Add(student);
                        if (true)
                        {
                            
                        } 
                    }

                    Console.WriteLine("Student Enrollment Successfully!");
                    Console.WriteLine(student.GetDetails());
                    Console.WriteLine($"Date: {dateTime}");
                    Console.WriteLine();
                }
                                
            }
        }


    }
    public void DisplayAllRecords()
    {
        Console.WriteLine("============Student Records============");
        int totalStudent = 0;
        foreach (Person person in _students)
        {
            string type = person.GetType().ToString();
            
            if (type == "Student")
            {
                totalStudent ++;
                Console.WriteLine($"{totalStudent}. {person.GetDetails()}");
            }
            
        }
        Console.WriteLine();
        Console.WriteLine($"Total Student: {totalStudent}");
        Console.WriteLine();

        Console.WriteLine("============Teachers Records============");
        int totalTeachers = 0;
 
        foreach (Person person in _teachers)
        {
            string type = person.GetType().ToString();
            
            if (type == "Teacher")
            {
                totalTeachers ++;
                Console.WriteLine($"{totalTeachers}. {person.GetDetails()}");
            }
        
        }
        Console.WriteLine($"Total Teachers: {totalTeachers}");
        Console.WriteLine();
    }
    public void DisplayStudentRecordsOnly()
    {
        Console.WriteLine("============Student Records============");
        int totalStudent = 0;
        foreach (Person person in _students)
        {
            string type = person.GetType().ToString();
            
            if (type == "Student")
            {
                totalStudent ++;
                Console.WriteLine($"{totalStudent}. {person.GetDetails()}");
            }
            
        }
        Console.WriteLine();
        Console.WriteLine($"Total Student: {totalStudent}");
        Console.WriteLine();
    }
    public void DisplayTeachersRecordsOnly()
    {
        Console.WriteLine("============Teachers Records============");
        int totalTeachers = 0;
 
        foreach (Person person in _teachers)
        {
            string type = person.GetType().ToString();
            
            if (type == "Teacher")
            {
                totalTeachers ++;
                Console.WriteLine($"{totalTeachers}. {person.GetDetails()}");
            }
        
        }
        Console.WriteLine();
        Console.WriteLine($"Total Teachers: {totalTeachers}");
        Console.WriteLine();
    }
    public void AddStudent()
    {
        Console.Write("Student First Name: ");
        string firstName = Console.ReadLine();

        Console.Write("Student Last Name: ");
        string lastName = Console.ReadLine();
 
        Console.Write("Student Identification Number(ID): ");
        string id = Console.ReadLine();

        foreach (Person person in _students)
        {
            while (id == person.GetID())
            {
                Console.WriteLine("You can't use this ID, There is someone with this same id. Enter your id as shown on your ID_Card.");
                Console.Write("Student Identification Number(ID): ");
                id = Console.ReadLine();
            }

        }
 

        Console.Write("Student Email: ");
        string email = Console.ReadLine();
        
        Console.Write("Student Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Student Major: ");
        string major = Console.ReadLine();

        Console.Write("What Program you want to study: ");
        string course = Console.ReadLine();

        Console.Write("How many Credits you got from your wassce Result? ");
        string wassceGrades = Console.ReadLine();
        
        int wassceGradesInt = int.Parse(wassceGrades);

        // if student has less than 5 credits and is below 18, student denied
        // && grades >= 5
        if (age >= 18 && wassceGradesInt >= 5 )
        {
            Student student = new Student(id, firstName, lastName, email, age, major, course, wassceGrades);
            _students.Add(student);
            Console.WriteLine("Student Added Successfully!");
        }
        else
        {
            Console.WriteLine("Student Denied! Your age or Credits scored is not allow.");
        }
        Console.WriteLine();
    }
    public void AddTeacher()
    {
        Console.Write("Teacher First Name: ");
        string firstName = Console.ReadLine();

        Console.Write("Teacher Last Name: ");
        string lastName = Console.ReadLine();

        Console.Write("Teacher Identification Number(ID): ");
        string id = Console.ReadLine();
        
        Console.Write("Teacher Email: ");
        string email = Console.ReadLine();
        
        Console.Write("Teacher's Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Teacher Department: ");
        string department = Console.ReadLine();

        Console.Write("Teacher OfficeLocation: ");
        string officeLocation = Console.ReadLine();

        if (age >= 18)
        {
            Teacher teacher = new Teacher(id, firstName, lastName, email, age, department, officeLocation);
            _teachers.Add(teacher);
            Console.WriteLine("Teacher Added Successfully!");

        }
        else
        {
            Console.WriteLine("Teacher is Below age limit to teach in this school!");
        }
    }
    public void FindPersonById()
    {
        AccesCodeVerification();

        Console.Write("Input ID? ");
        string userInput = Console.ReadLine();

        foreach (Person person in _students)
        {
            if (userInput == person.GetID())
            {
                Console.WriteLine($"{person.GetDetails()}");
            }
            else
            {
                Console.WriteLine("Person not found.");
            }
        }
    }
    public void AccesCodeVerification()
    {
        string accessCode = "04519005Gborie";
        Console.Write("Enter Accesscode: ");

        string accessInput = Console.ReadLine();
        if (accessInput == accessCode)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Invalid Access Code. You dont have permission to delete records.");
            return;
        }
    }
    public void DeleteRecord()
    {
        AccesCodeVerification();

        Console.Write("Input ID? ");
        string userInput = Console.ReadLine();

        foreach (Student person in _students)
        {
            if (userInput == person.GetID())
            {
                Console.WriteLine($"{person.GetDetails()}");

                Console.WriteLine();
                Console.Write("Are you Sure? Yes/No: ");

                string deleteChoices = Console.ReadLine().ToLower();
                if (deleteChoices == "yes" || deleteChoices == "y")
                {
                    _students.Remove(person);
                    Console.WriteLine("Deleted successfully!");
                    return;
                }
                else
                {
                    return;
                }
            }
        }
        
    }
    public void SaveToFile()
    {
        
        string filename = "SchoolDatabase";
        Console.WriteLine("Saving File...");
        

        using (StreamWriter outputfile = new StreamWriter(filename))
        {
            foreach (Person p in _students)
            {
                outputfile.WriteLine($"{p.GetSaveString()}");
                // outputfile.WriteLine($"");
            }
            foreach (Person p in _teachers)
            {
                outputfile.WriteLine($"{p.GetSaveString()}");
            }
        }
        Console.WriteLine("Done!");
    }
    public void LoadFromFile()
    {
        string filename = "SchoolDatabase";


        string[] lines = System.IO.File.ReadAllLines(filename);
        Console.WriteLine("Loading File...");
        _students.Clear();
        _teachers.Clear();
        
        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("|", 7);
            string studentOrTeacher = parts[0];
            string id = parts[1];
            string firstName = parts[2];
            string lastName = parts[3];
            string email = parts[4];
            int age = int.Parse(parts[5]);

            if (studentOrTeacher == "Student")
            {
                // student
                string[] majorCourseGrades = parts[6].Split("|",3);
                string major  = majorCourseGrades[0]; 
                string course = majorCourseGrades[1];
                string grades = majorCourseGrades[2];

                Student student = new Student(id, firstName, lastName, email, age, major, course, grades);
                _students.Add(student);
            }
            else if (studentOrTeacher == "Teacher")
            {
                string[] departmentOfficeLocatio = parts[6].Split("|", 2);
                string department = departmentOfficeLocatio[0];
                string officeLocation = departmentOfficeLocatio[1];
                Teacher teacher = new Teacher(id, firstName, lastName, email, age, department, officeLocation);
                _teachers.Add(teacher);
            }

        }
        Console.WriteLine("Done!");
    }
}