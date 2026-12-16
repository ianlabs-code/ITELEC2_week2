
using Microsoft.Data.SqlClient;
using System.Data;

namespace Week3_Prototype
{
    public class StudentRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=Week4StudentDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        // CREATE: Add a student
        public void Add(Student student)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO dbo.Students
                  (FullName, Course, YearLevel)
                  VALUES (@FullName, @Course, @YearLevel)", conn);

            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100)
                .Value = student.FullName;

            cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20)
                .Value = student.Course;

            cmd.Parameters.Add("@YearLevel", SqlDbType.Int)
                .Value = student.YearLevel;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // READ: Get all students
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using SqlConnection conn =
                new SqlConnection(connectionString);

            using SqlCommand cmd = new SqlCommand(
                @"SELECT StudentId, FullName, Course, YearLevel
                  FROM dbo.Students
                  ORDER BY StudentId", conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Course = reader.GetString(2),
                    YearLevel = reader.GetInt32(3)
                });
            }

            return students;
        }

        // UPDATE: Update one selected student
        public int Update(Student student)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            using SqlCommand cmd = new SqlCommand(
                @"UPDATE dbo.Students
                  SET FullName = @FullName,
                      Course = @Course,
                      YearLevel = @YearLevel
                  WHERE StudentId = @StudentId", conn);

            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100)
                .Value = student.FullName;

            cmd.Parameters.Add("@Course", SqlDbType.NVarChar, 20)
                .Value = student.Course;

            cmd.Parameters.Add("@YearLevel", SqlDbType.Int)
                .Value = student.YearLevel;

            cmd.Parameters.Add("@StudentId", SqlDbType.Int)
                .Value = student.StudentId;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        // DELETE: Delete one selected student
        public int Delete(int studentId)
        {
            using SqlConnection conn =
                new SqlConnection(connectionString);

            using SqlCommand cmd = new SqlCommand(
                @"DELETE FROM dbo.Students
                  WHERE StudentId = @StudentId", conn);

            cmd.Parameters.Add("@StudentId", SqlDbType.Int)
                .Value = studentId;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
