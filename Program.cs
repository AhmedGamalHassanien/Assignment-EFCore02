using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EFCore02

{
    #region Models

    // Department Table
    public class Department
    {
        public int DepId { get; set; }
        public string DepName { get; set; }

        // Relations
        public ICollection<Student> Students { get; set; }
        public ICollection<Instructor> Instructors { get; set; }
    }

    // Student Table
    public class Student
    {
        public int StudentId { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }

        // Relation to Department
        public int Dep_Id { get; set; }
        public Department Department { get; set; }

        // Relation to Courses (many-to-many)
        public ICollection<Enrollment> Enrollments { get; set; }
    }

    // Instructor Table
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }

        // Relation to Department
        public int Dep_Id { get; set; }
        public Department Department { get; set; }

        // Relation to Courses (many-to-many)
        public ICollection<CourseAssignment> CourseAssignments { get; set; }
    }

    // Course Table
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }

        // Relation to Students (many-to-many)
        public ICollection<Enrollment> Enrollments { get; set; }

        // Relation to Instructors (many-to-many)
        public ICollection<CourseAssignment> CourseAssignments { get; set; }
    }

    // Many-to-Many Student ↔ Course
    public class Enrollment
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }

    // Many-to-Many Instructor ↔ Course
    public class CourseAssignment
    {
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }

    #endregion

    #region DbContext

    public class ITIDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<CourseAssignment> CourseAssignments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Beginner style: hardcode connection string
            optionsBuilder.UseSqlServer(@"Server=.;Database=ITISchemaDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Enrollment (many-to-many)
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentId, e.CourseId });

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // CourseAssignment (many-to-many)
            modelBuilder.Entity<CourseAssignment>()
                .HasKey(ca => new { ca.InstructorId, ca.CourseId });

            modelBuilder.Entity<CourseAssignment>()
                .HasOne(ca => ca.Instructor)
                .WithMany(i => i.CourseAssignments)
                .HasForeignKey(ca => ca.InstructorId);

            modelBuilder.Entity<CourseAssignment>()
                .HasOne(ca => ca.Course)
                .WithMany(c => c.CourseAssignments)
                .HasForeignKey(ca => ca.CourseId);
        }
    }

    #endregion

    #region Program
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("ITI Schema with Relations");

            using var context = new ITIDbContext();
            context.Database.EnsureCreated();
            Console.WriteLine("Database created.");

            // Add a Department
            var dep = new Department { DepName = "Computer Science" };
            context.Departments.Add(dep);
            context.SaveChanges();

            // Add a Student
            var student = new Student
            {
                FName = "Ahmed",
                LName = "Gamal",
                Address = "Alexandria",
                Age = 22,
                Dep_Id = dep.DepId
            };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            // Add an Instructor
            var instructor = new Instructor
            {
                Name = "Dr.Ali",
                Dep_Id = dep.DepId
            };
            context.Instructors.Add(instructor);
            await context.SaveChangesAsync();

            // Add a Course
            var course = new Course { Title = "C# Programming" };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            // Enroll student into course
            context.Enrollments.Add(new Enrollment
            {
                StudentId = student.StudentId,
                CourseId = course.CourseId
            });
            await context.SaveChangesAsync();

            // Assign course to instructor
            context.CourseAssignments.Add(new CourseAssignment
            {
                InstructorId = instructor.InstructorId,
                CourseId = course.CourseId
            });
            await context.SaveChangesAsync();

            Console.WriteLine("Data inserted successfully!");
        }
    }
    #endregion
}
