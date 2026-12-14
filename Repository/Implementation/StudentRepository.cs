using WebApp.Repository.Interface;
using WebApp.Models;
using System.Data.SqlClient;
using System.Data;

namespace WebApp.Repository.Implementation
{
    public class StudentRepository: IStudentRepository
    {
        private readonly string _ConnectionString;
        public StudentRepository(IConfiguration configuration)
        {
            _ConnectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> CreateUpdateStudentRepo(CreateUpdateStudentDetailsDto model)
        {
            using(SqlConnection con = new SqlConnection(_ConnectionString))
            {
                await con.OpenAsync();

                using(SqlCommand cmd = new SqlCommand("usp_InsertStudentDetails", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@FName", model.FName);
                    cmd.Parameters.AddWithValue("@LName", model.LName);
                    cmd.Parameters.AddWithValue("@MName", model.MName);
                    cmd.Parameters.AddWithValue("@Roll", model.Roll);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);
                    var rowAffected = await cmd.ExecuteNonQueryAsync();
                    return rowAffected > 0;
                }
            }
        }


        public async Task<List<CreateUpdateStudentDetailsDto>> GetStudentsRepoAsyc(int? id)
        {
            List<CreateUpdateStudentDetailsDto> lst = new List<CreateUpdateStudentDetailsDto>();

            using(SqlConnection con = new SqlConnection(_ConnectionString))
            {
                await con.OpenAsync();

                using(SqlCommand cmd = new SqlCommand("usp_GetStudentDetail", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    using(SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                        {
                            lst.Add(new CreateUpdateStudentDetailsDto
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FName = ("" + reader["FName"]),
                                MName = ("" + reader["MName"]),
                                LName = ("" + reader["LName"]),
                                Roll = ("" + reader["Roll"]),
                                Phone = ("" + reader["Phone"])
                            });
                        }
                    }
                }
            }

            return lst;
        }

        public async Task<bool> AddUpdateStudentGrade(StudentGradesDto model)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    await con.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("usp_AddUpdateStudentGrade", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@GradeId", model.GradeId);
                        cmd.Parameters.AddWithValue("@StudentId", model.StundentId);
                        cmd.Parameters.AddWithValue("@Subject", model.Subject);
                        cmd.Parameters.AddWithValue("@Marks", model.Marks);
                        cmd.Parameters.AddWithValue("@Grade", model.Grade);
                        var rowAffected = await cmd.ExecuteNonQueryAsync();
                        return rowAffected > 0;
                    }
                }
            }
            catch(SqlException ex)
            {
                if(ex.Number == 547)
                {
                    // Foreign Key Constraint Voilation 
                    throw new Exception("Invalid StudentId , Student does not exist",ex);                  
                }

                throw;
            }   
        }


        public async Task<List<StudentGradesDto>> StudentGradesByStudentIdRepo(int? studentId)
        {
            List<StudentGradesDto> lst = new List<StudentGradesDto>();

            using(SqlConnection con = new SqlConnection(_ConnectionString))
            {
                await con.OpenAsync();

                using(SqlCommand cmd = new SqlCommand("usp_GetStudentGradesByStudentId", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;


                    using(SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                        {
                            lst.Add(new StudentGradesDto
                            {
                                GradeId = Convert.ToInt32(reader["GradeId"]),
                                StundentId = Convert.ToInt32(reader["StundentId"]),
                                Subject = ("" + reader["Subject"]),
                                Marks = Convert.ToDecimal(reader["Marks"]),
                                Grade = ("" + reader["Grade"])
                            });
                        }
                    }
                }
            }

            return lst;
        }


        // Student Registration | 
        public async Task<bool> StudentRegistration(StudentLogin model)
        {
            using(SqlConnection con = new SqlConnection(_ConnectionString))
            {
                await con.OpenAsync();

                using(SqlCommand cmd = new SqlCommand("usp_StudentRegistration", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@Email", model.EmailId);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    var rowAffected = await cmd.ExecuteNonQueryAsync();
                    return rowAffected > 0;
                }
            }
        }


        // Student Login | 
        public async Task<bool> StudentLogin(StudentLogin model)
        {
            using (SqlConnection con = new SqlConnection(_ConnectionString))
            {
                await con.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("usp_StudentLogin", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmailId", model.EmailId);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    
                    using(SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt.Rows.Count > 0;
                    }
                }
            }
        }








        }
}
