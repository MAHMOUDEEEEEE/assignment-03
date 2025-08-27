using System.Collections.Generic;

namespace assignment_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            using (var context = new ITIEntities())
            {
               
                var students = context.Students.Include("Department");
                foreach (var st in students)
                {
                    Console.WriteLine($"{st.St_Name} - {st.Department.Dept_Name}");
                }

                
                var student = context.Students.First();
                foreach (var crs in student.Courses)
                {
                    Console.WriteLine($"{student.St_Name} -> {crs.Crs_Name}");
                }
            }

            #endregion
            #region 2
            using (var db = new ITIEntities())
            {
                
                db.Students.Add(new Student { St_Id = 1, St_Name = "Ali" });
                db.SaveChanges();

                
                foreach (var s in db.Students)
                    Console.WriteLine(s.St_Name);

                
                var st = db.Students.FirstOrDefault(x => x.St_Id == 1);
                if (st != null) { st.St_Name = "Ali Updated"; db.SaveChanges(); }

                
                var st2 = db.Students.FirstOrDefault(x => x.St_Id == 1);
                if (st2 != null) { db.Students.Remove(st2); db.SaveChanges(); }
            }

            #endregion
            #region 3
            public class Student
        {
            public int St_Id { get; set; }
            public string St_Name { get; set; }

            public int Dept_Id { get; set; }
            public Department Department { get; set; }
        }

        public class Department
        {
            public int Dept_Id { get; set; }
            public string Dept_Name { get; set; }

            public ICollection<Student> Students { get; set; }
        }

        public class ITIDbContext : DbContext
        {
            public DbSet<Student> Students { get; set; }
            public DbSet<Department> Departments { get; set; }
        }

        #endregion
    }
}
}
