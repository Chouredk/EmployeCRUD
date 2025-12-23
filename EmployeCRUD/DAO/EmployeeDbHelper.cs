using EmployeCRUD.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;  // For CommandType


namespace EmployeCRUD.DAO
{


    public class EmployeeDao
    {
        private readonly string _connectionString;

        public EmployeeDao(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetAllEmployees", con) { CommandType = CommandType.StoredProcedure };

            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Employee
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"]?.ToString(),
                    Age = dr["Age"] == DBNull.Value ? null : (int?)Convert.ToInt32(dr["Age"]),
                    Email = dr["Email"]?.ToString(),
                    Department = dr["Department"]?.ToString(),
                    Salary = dr["Salary"] == DBNull.Value ? null : (decimal?)Convert.ToDecimal(dr["Salary"]),
                    JoinDate = dr["JoinDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(dr["JoinDate"])
                });
            }

            return list;
        }

        public Employee GetEmployeeById(int id)
        {
            Employee emp = null;

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetEmployeeById", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                emp = new Employee
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = dr["Name"]?.ToString(),
                    Age = dr["Age"] == DBNull.Value ? null : (int?)Convert.ToInt32(dr["Age"]),
                    Email = dr["Email"]?.ToString(),
                    Department = dr["Department"]?.ToString(),
                    Salary = dr["Salary"] == DBNull.Value ? null : (decimal?)Convert.ToDecimal(dr["Salary"]),
                    JoinDate = dr["JoinDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(dr["JoinDate"])
                };
            }

            return emp;
        }

        public void InsertEmployee(Employee e)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_InsertEmployee", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Name", e.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", e.Age ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", e.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Department", e.Department ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Salary", e.Salary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@JoinDate", e.JoinDate ?? (object)DBNull.Value);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateEmployee(Employee e)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_UpdateEmployee", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Id", e.Id);
            cmd.Parameters.AddWithValue("@Name", e.Name ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", e.Age ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", e.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Department", e.Department ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Salary", e.Salary ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@JoinDate", e.JoinDate ?? (object)DBNull.Value);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteEmployee(int id)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_DeleteEmployee", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }




        public bool ValidateUser(string username, string password)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_ValidateUser", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            con.Open();
            var dr = cmd.ExecuteReader();

            return dr.Read(); // true = valid user
        }

    }
}
