using SchoolEntity.DAL;
using SchoolEntity.Repositories;

namespace SchoolEntity;
public class Program
{
    public static void Main(string[] args)
    {
        using var context = new SchoolContext();

        var countryRepo = new CountryRepository(context);
        var cityRepo = new CityRepository(context);
        var townshipRepo = new TownshipRepository(context);
        var streetRepo = new StreetRepository(context);

        var  azerbaijan = countryRepo.AddCountry("Azerbaijan");
        var turkey = countryRepo.AddCountry("Turkey");

        var baku = cityRepo.AddCity("Baku", azerbaijan.Id);
        var sumqayit = cityRepo.AddCity("Sumqayit", azerbaijan.Id);
        var istanbul = cityRepo.AddCity("Istanbul", turkey.Id);

        var nizami = townshipRepo.AddTownship("Nizami", baku.Id);
        var narimanov = townshipRepo.AddTownship("Narimanov", baku.Id);
        var kadikoy = townshipRepo.AddTownship("Kadikoy", istanbul.Id);

        var fountain = streetRepo.AddStreet("Fountains Street", nizami.Id);
        var liberty = streetRepo.AddStreet("Liberty Street", narimanov.Id);
        var bahariye = streetRepo.AddStreet("Bahariye Street", kadikoy.Id);


        var streets = streetRepo.GetAllStreets();
        Console.WriteLine("Streets:");
        foreach (var s in streets)
        {
            Console.WriteLine($"{s.Name}, Township: {s.Township.Name}, City: {s.Township.City.Name}, Country: {s.Township.City.Country.Name}");
        }


        var schoolRepo = new SchoolRepository(context);
        var groupRepo = new GroupRepository(context);
        var teacherRepo = new TeacherRepository(context);
        var studentRepo = new StudentRepository(context);
        var subjectRepo = new SubjectRepository(context);

        var school1 = schoolRepo.AddSchool("Greenwood High", fountain.Id);
        var school2 = schoolRepo.AddSchool("Sunrise Academy", liberty.Id);

        var group1 = groupRepo.AddGroup("9A", school1.Id);
        var group2 = groupRepo.AddGroup("10B", school1.Id);
        var group3 = groupRepo.AddGroup("8C", school2.Id);

        var teacher1 = teacherRepo.AddTeacher("Mr. Ali", school1.Id);
        var teacher2 = teacherRepo.AddTeacher("Mrs. Sara", school1.Id);
        var teacher3 = teacherRepo.AddTeacher("Mr. John", school2.Id);

        var student1 = studentRepo.AddStudent("Aydin", group1.Id);
        var student2 = studentRepo.AddStudent("Leyla", group2.Id);
        var student3 = studentRepo.AddStudent("Elvin", group3.Id);

        var math = subjectRepo.AddSubject("Mathematics");
        var physics = subjectRepo.AddSubject("Physics");

        var fetchedSchool = schoolRepo.GetSchoolById(school1.Id);
        Console.WriteLine($"School by Id: {fetchedSchool?.Name}");

        var fetchedStudent = studentRepo.GetStudentById(student1.Id);
        Console.WriteLine($"Student by Id: {fetchedStudent?.Name}, Group: {fetchedStudent?.Group.Name}, School: {fetchedStudent?.Group.School.Name}");
    }
}
