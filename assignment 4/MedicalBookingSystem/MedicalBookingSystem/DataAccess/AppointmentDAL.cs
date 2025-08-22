using System;
using MedicalBookingSystem.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace MedicalBookingSystem.DataAccess
{
    public class AppointmentDAL
    {
        public static List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            List<Appointment> appointments = new List<Appointment>();
            string query = "SELECT a.*, d.FullName as DoctorName FROM Appointments a " +
                         "JOIN Doctors d ON a.DoctorID = d.DoctorID " +
                         "WHERE a.PatientID = @PatientID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PatientID", patientId)
            };

            using (SqlDataReader reader = DatabaseHelper.ExecuteReader(query, parameters))
            {
                while (reader.Read())
                {
                    appointments.Add(new Appointment
                    {
                        AppointmentID = Convert.ToInt32(reader["AppointmentID"]),
                        DoctorID = Convert.ToInt32(reader["DoctorID"]),
                        DoctorName = reader["DoctorName"].ToString(),
                        PatientID = patientId,
                        AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                        Notes = reader["Notes"].ToString()
                    });
                }
            }

            return appointments;
        }

        public static bool AddAppointment(int doctorId, int patientId, DateTime appointmentDate, string notes)
        {
            string query = "INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) " +
                         "VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@PatientID", patientId),
                new SqlParameter("@AppointmentDate", appointmentDate),
                new SqlParameter("@Notes", notes)
            };

            try
            {
                // Check doctor availability
                if (!DoctorDAL.GetDoctorById(doctorId)?.Availability ?? false)
                {
                    MessageBox.Show("Doctor is not available", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool UpdateAppointment(int appointmentId, DateTime newDate)
        {
            string query = "UPDATE Appointments SET AppointmentDate = @NewDate WHERE AppointmentID = @AppointmentID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@AppointmentID", appointmentId),
                new SqlParameter("@NewDate", newDate)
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

        public static bool DeleteAppointment(int appointmentId)
        {
            string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@AppointmentID", appointmentId)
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
