using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using MedicalBookingSystem.Models;
using System.Data;

namespace MedicalBookingSystem.DataAccess
{
    public class PatientDAL
    {
        public static List<Patient> GetAllPatients()
        {
            List<Patient> patients = new List<Patient>();
            string query = "SELECT PatientID, FullName, Email FROM Patients";

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query))
            {
                while (reader.Read())
                {
                    patients.Add(new Patient
                    {
                        PatientID = Convert.ToInt32(reader["PatientID"]),
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString()
                    });
                }
            }

            return patients;
        }

        public static Patient GetPatientById(int patientId)
        {
            string query = "SELECT * FROM Patients WHERE PatientID = @PatientID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PatientID", patientId)
            };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    return new Patient
                    {
                        PatientID = Convert.ToInt32(reader["PatientID"]),
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                }
            }

            return null;
        }

        public static bool AddPatient(string fullName, string email)
        {
            string query = "INSERT INTO Patients (FullName, Email) VALUES (@FullName, @Email)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email)
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
