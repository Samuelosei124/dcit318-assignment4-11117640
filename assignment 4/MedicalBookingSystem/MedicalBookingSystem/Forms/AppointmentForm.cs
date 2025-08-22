using System;
using System.Windows.Forms;
using System.Data;
using MedicalBookingSystem.DataAccess;
using MedicalBookingSystem.Models;

namespace MedicalBookingSystem.Forms
{
    public partial class AppointmentForm : Form
    {
        private ComboBox cmbDoctors;
        private DateTimePicker dtpAppointmentDate;
        private TextBox txtNotes;
        private Button btnBook;
        private Button btnCancel;

        public AppointmentForm()
        {
            InitializeComponent();
            InitializeAppointmentForm();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Name = "AppointmentForm";
            this.Text = "Book Appointment";
            this.ResumeLayout(false);
        }

        private void InitializeAppointmentForm()
        {
            // Create form layout
            TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(10),
                AutoSize = true
            };

            // Add labels and controls
            tableLayoutPanel.Controls.AddRange(new Control[]
            {
                new Label { Text = "Doctor:" },
                new ComboBox { Name = "cmbDoctors", Dock = DockStyle.Fill },
                new Label { Text = "Patient:" },
                new ComboBox { Name = "cmbPatients", Dock = DockStyle.Fill },
                new Label { Text = "Appointment Date:" },
                new DateTimePicker { Name = "dtpAppointment", Format = DateTimePickerFormat.Short },
                new Label { Text = "Notes:" },
                new TextBox { Name = "txtNotes", Dock = DockStyle.Fill, Multiline = true, Height = 100 }
            });

            // Add buttons
            Button btnBook = new Button { Text = "Book Appointment", Dock = DockStyle.Bottom };
            Button btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Bottom };

            // Add controls to form
            Controls.AddRange(new Control[] { tableLayoutPanel, btnBook, btnCancel });

            // Add event handlers
            btnBook.Click += (s, e) => BookAppointment();
            btnCancel.Click += (s, e) => Close();
        }

        private void BookAppointment()
        {
            // TODO: Implement appointment booking logic
            MessageBox.Show("Appointment booking will be implemented after database setup");
        }
    }
}
