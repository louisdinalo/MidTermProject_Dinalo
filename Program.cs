using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

enum Menu
{
	RegisterStudent = 1,
	EnrollSubjects,
	EnterGrades,
	ShowGrades,
	Exit
}

class Subject
{
	public string SubjectID;
	public string SubjectName;
	public int Grade;
}

class Student
{
	public string FirstName;
	public string MiddleInitial;
	public string LastName;
	public string Birthdate;
	public int Age;
	public string Address;
	public string Contact;
	public string Course;
	public int Year;

	public List<Subject> Subjects = new List<Subject>();
}

class Program
{
	static List<Student> students = new List<Student>();

	static string txtFile = "students.txt";
	static string jsonFile = "students.json";

	static void Main()
	{
		LoadFromJson();

		while (true)
		{
			Console.Clear();

			Console.WriteLine("╔════════════════════════════╗");
			Console.WriteLine("║         Main Menu          ║");
			Console.WriteLine("║ 1. Register Student        ║");
			Console.WriteLine("║ 2. Enroll Student Subjects ║");
			Console.WriteLine("║ 3. Enter Grades            ║");
			Console.WriteLine("║ 4. Show Grade by Student   ║");
			Console.WriteLine("║ 5. Exit                    ║");
			Console.WriteLine("╚════════════════════════════╝");

			Console.Write("Enter Choice: ");

			int choice;

			if (!int.TryParse(Console.ReadLine(), out choice))
			{
				Console.WriteLine("Invalid input.");
				Console.ReadKey();
				continue;
			}

			Menu menu = (Menu)choice;

			switch (menu)
			{
				case Menu.RegisterStudent:
					RegisterStudent();
					break;

				case Menu.EnrollSubjects:
					EnrollSubjects();
					break;

				case Menu.EnterGrades:
					EnterGrades();
					break;

				case Menu.ShowGrades:
					ShowGrades();
					break;

				case Menu.Exit:
					return;
			}

			Console.WriteLine("\nPress any key...");
			Console.ReadKey();
		}
	}

	static bool ValidName(string name)
	{
		foreach (char c in name)
		{
			if (char.IsDigit(c))
				return false;
		}
		return true;
	}

	static int CalculateAge(DateTime birth)
	{
		DateTime today = DateTime.Today;
		int age = today.Year - birth.Year;

		if (birth.Date > today.AddYears(-age))
			age--;

		return age;
	}

	static void RegisterStudent()
	{
		Student s = new Student();

		while (true)
		{
			Console.Write("First Name: ");
			string input = Console.ReadLine();

			if (ValidName(input))
			{
				s.FirstName = input;
				break;
			}

			Console.WriteLine("Name cannot contain numbers.");
		}

		Console.Write("Middle Initial: ");
		s.MiddleInitial = Console.ReadLine();

		while (true)
		{
			Console.Write("Last Name: ");
			string input = Console.ReadLine();

			if (ValidName(input))
			{
				s.LastName = input;
				break;
			}

			Console.WriteLine("Name cannot contain numbers.");
		}

		DateTime birth;

		while (true)
		{
			Console.Write("Birthdate (yyyy-mm-dd): ");

			if (DateTime.TryParse(Console.ReadLine(), out birth))
				break;

			Console.WriteLine("Invalid date format.");
		}

		s.Birthdate = birth.ToShortDateString();
		s.Age = CalculateAge(birth);

		Console.WriteLine("Age: " + s.Age);

		Console.Write("Address: ");
		s.Address = Console.ReadLine();

		Console.Write("Contact Number: ");
		s.Contact = Console.ReadLine();

		Console.Write("Course: ");
		s.Course = Console.ReadLine();

		Console.Write("Year: ");
		s.Year = int.Parse(Console.ReadLine());

		students.Add(s);

		SaveToTxt();
		SaveToJson();

		Console.WriteLine("\nStudent Registered Successfully!");
	}

	static Student SelectStudent()
	{
		if (students.Count == 0)
		{
			Console.WriteLine("No students registered.");
			return null;
		}

		Console.WriteLine("\nEnrolled Students:");

		for (int i = 0; i < students.Count; i++)
		{
			Console.WriteLine($"{i + 1}. {students[i].FirstName} {students[i].LastName}");
		}

		Console.Write("\nSelect student number: ");
		int choice;

		if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > students.Count)
		{
			Console.WriteLine("Invalid selection.");
			return null;
		}

		return students[choice - 1];
	}

	static void EnrollSubjects()
	{
		Student s = SelectStudent();
		if (s == null) return;

		Subject sub = new Subject();

		Console.Write("Subject ID: ");
		sub.SubjectID = Console.ReadLine();

		Console.Write("Subject Name: ");
		sub.SubjectName = Console.ReadLine();

		s.Subjects.Add(sub);

		SaveToJson();

		Console.WriteLine("Subject Enrolled!");
	}

	static void EnterGrades()
	{
		Student s = SelectStudent();
		if (s == null) return;

		foreach (var sub in s.Subjects)
		{
			Console.Write($"Enter grade for {sub.SubjectName}: ");
			sub.Grade = int.Parse(Console.ReadLine());
		}

		SaveToJson();

		Console.WriteLine("Grades Saved!");
	}

	static void ShowGrades()
	{
		Student s = SelectStudent();
		if (s == null) return;

		Console.WriteLine($"\nStudent: {s.FirstName} {s.LastName}");

		foreach (var sub in s.Subjects)
		{
			Console.WriteLine($"{sub.SubjectName} - {sub.Grade}");
		}
	}

	static void SaveToTxt()
	{
		using (StreamWriter writer = new StreamWriter(txtFile))
		{
			foreach (var s in students)
			{
				writer.WriteLine($"{s.FirstName} {s.LastName} - {s.Course} Year {s.Year}");
			}
		}
	}

	static void SaveToJson()
	{
		string json = JsonSerializer.Serialize(students);
		File.WriteAllText(jsonFile, json);
	}

	static void LoadFromJson()
	{
		if (File.Exists(jsonFile))
		{
			string json = File.ReadAllText(jsonFile);
			students = JsonSerializer.Deserialize<List<Student>>(json);
		}
	}
}