using System;
using MedicalBookingSystem.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace MedicalBookingSystem.DataAccess
{
    public class DoctorDAL
    {
        public static List<Doctor> GetAllDoctors()
        {
            List<Doctor> doctors = new List<Doctor>();
            string query = "SELECT DoctorID, FullName, Specialty, Availability FROM Doctors";

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query))
            {
                while (reader.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorID = Convert.ToInt32(reader["DoctorID"]),
                        FullName = reader["FullName"].ToString(),
                        Specialty = reader["Specialty"].ToString(),
                        Availability = Convert.ToBoolean(reader["Availability"])
                    });
                }
            }

            return doctors;
        }

        public static Doctor GetDoctorById(int doctorId)
        {
            string query = "SELECT * FROM Doctors WHERE DoctorID = @DoctorID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoctorID", doctorId)
            };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    return new Doctor
                    {
                        DoctorID = Convert.ToInt32(reader["DoctorID"]),
                        FullName = reader["FullName"].ToString(),
                        Specialty = reader["Specialty"].ToString(),
                        Availability = Convert.ToBoolean(reader["Availability"])
                    };
                }
            }

            return null;
        }

        public static bool UpdateDoctorAvailability(int doctorId, bool availability)
        {
            string query = "UPDATE Doctors SET Availability = @Availability WHERE DoctorID = @DoctorID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@Availability", availability)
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
