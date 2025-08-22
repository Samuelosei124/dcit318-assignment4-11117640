using System;
using System.Windows.Forms;

namespace MedicalBookingSystem.Forms
{
    public partial class MainForm : Form
    {
        private Button? btnDoctors;
        private Button? btnAppointments;
        private Button? btnBookAppointment;
        public MainForm()
        {
            InitializeComponent();
            InitializeNavigation();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "MainForm";
            this.Text = "Medical Booking System";
            this.ResumeLayout(false);
        }

        private void InitializeNavigation()
        {
            // Create buttons for navigation
            btnDoctors = new Button { Text = "View Doctors", Dock = DockStyle.Top, Height = 50 };
            btnAppointments = new Button { Text = "Manage Appointments", Dock = DockStyle.Top, Height = 50 };
            btnBookAppointment = new Button { Text = "Book Appointment", Dock = DockStyle.Top, Height = 50 };

            // Add buttons to form
            Controls.AddRange(new Control[] { btnDoctors, btnAppointments, btnBookAppointment });

            // Add click event handlers
            btnDoctors.Click += (s, e) => OpenDoctorListForm();
            btnAppointments.Click += (s, e) => OpenManageAppointmentsForm();
            btnBookAppointment.Click += (s, e) => OpenAppointmentForm();
        }

        private void OpenDoctorListForm()
        {
            var form = new DoctorListForm();
            form.ShowDialog();
        }

        private void OpenManageAppointmentsForm()
        {
            var form = new ManageAppointmentsForm();
            form.ShowDialog();
        }

        private void OpenAppointmentForm()
        {
            var form = new AppointmentForm();
            form.ShowDialog();
        }
    }
}
