using Microsoft.EntityFrameworkCore;
using WebApplication4.Model;

namespace WebApplication4.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext appDbContext;
        public StudentService(AppDbContext appDbContext) { 
            this.appDbContext = appDbContext;
        }
        public async Task<IEnumerable<Student>> GetAllStudents() {
            var student = await appDbContext.Students.ToListAsync();
            return student;
        }
        public async Task<Student> GetStudentById(int id) {
            var student = await appDbContext.Students.FindAsync(id);
            return student;
        }
        public async Task<Student> CreateStudent(Student student) {
            var createStudent = new Student
            {
                studentName = student.studentName,
                studentDescription = student.studentDescription,
                birth_Date = student.birth_Date,
                school = student.school,
                subject_Id = student.subject_Id
            };
            await appDbContext.Students.AddAsync(createStudent);
            await appDbContext.SaveChangesAsync();
            return createStudent;
        }
        public async Task<Student> UpdateStudent(int id, Student student) {
            var updateStudent = await appDbContext.Students.FindAsync(id);
            updateStudent.studentName = student.studentName;
            updateStudent.studentDescription = student.studentDescription;
            updateStudent.birth_Date = student.birth_Date;
            updateStudent.school = student.school;
            updateStudent.subject_Id = student.subject_Id;


            await appDbContext.SaveChangesAsync();
            return updateStudent; 
        }
        public async Task<Student> DeleteStudent(int id) {
            var updateStudent = await appDbContext.Students.FindAsync(id);
            appDbContext.Remove(updateStudent);
            await appDbContext.SaveChangesAsync();
            return updateStudent;
        }
    }
}
