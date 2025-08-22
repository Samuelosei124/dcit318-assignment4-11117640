using System;
using System.Data;
using System.Windows.Forms;
using MedicalBookingSystem.DataAccess;
using MedicalBookingSystem.Models;

namespace MedicalBookingSystem.Forms
{
    public partial class DoctorListForm : Form
    {
        private DataGridView? dgvDoctors;
        private TextBox? txtSearch;
        private Button? btnSearch;
        private Button? btnRefresh;

        public DoctorListForm()
        {
            InitializeComponent();
            InitializeDoctorListForm();
            LoadDoctors();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DoctorListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Name = "DoctorListForm";
            this.Text = "Available Doctors";
            this.ResumeLayout(false);
        }

        private void InitializeDoctorListForm()
        {
            InitializeDoctorList();
        }

        private void InitializeDoctorList()
        {
            // Create DataGridView for displaying doctors
            dgvDoctors = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            // Add columns
            dgvDoctors.Columns.Add("DoctorID", "Doctor ID");
            dgvDoctors.Columns.Add("FullName", "Full Name");
            dgvDoctors.Columns.Add("Specialty", "Specialty");
            dgvDoctors.Columns.Add("Availability", "Availability");

            // Add DataGridView to form
            Controls.Add(dgvDoctors);

            // Create search panel
            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };
            
            // Initialize search controls with better styling
            txtSearch = new TextBox 
            { 
                Dock = DockStyle.Fill, 
                Height = 30,
                PlaceholderText = "Search by name or specialty..."
            };
            
            btnSearch = new Button 
            { 
                Text = "Search", 
                Dock = DockStyle.Right,
                Width = 80,
                Margin = new Padding(5, 0, 0, 0)
            };
            
            btnRefresh = new Button 
            { 
                Text = "⟳", 
                Dock = DockStyle.Right,
                Width = 40,
                Margin = new Padding(5, 0, 0, 0),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // Add controls to search panel
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);
            
            // Add search panel to form
            Controls.Add(searchPanel);
            
            // Style DataGridView
            if (dgvDoctors != null)
            {
                dgvDoctors.BackgroundColor = SystemColors.Window;
                dgvDoctors.BorderStyle = BorderStyle.None;
                dgvDoctors.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
                dgvDoctors.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvDoctors.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                dgvDoctors.RowHeadersVisible = false;
                dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }

            // Add event handlers
            btnSearch.Click += (s, e) => 
            {
                if (!string.IsNullOrWhiteSpace(txtSearch?.Text))
                {
                    SearchDoctors(txtSearch.Text);
                }
            };
            
            txtSearch.KeyDown += (s, e) => 
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtSearch?.Text))
                {
                    SearchDoctors(txtSearch.Text);
                }
            };
            
            btnRefresh.Click += (s, e) => 
            {
                if (txtSearch != null)
                {
                    txtSearch.Clear();
                    LoadDoctors();
                }
            };
        }

        private void LoadDoctors()
        {
            if (dgvDoctors == null) return;
            
            try
            {
                var doctors = DoctorDAL.GetAllDoctors();
                dgvDoctors.Rows.Clear();
                foreach (var doctor in doctors)
                {
                    dgvDoctors.Rows.Add(
                        doctor.DoctorID,
                        doctor.FullName,
                        doctor.Specialty,
                        doctor.Availability
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            if (txtSearch != null)
            {
                string searchTerm = txtSearch.Text;
                LoadDoctors(searchTerm);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (txtSearch != null)
            {
                txtSearch.Clear();
                LoadDoctors();
            }
        }

        private void LoadDoctors(string searchTerm)
        {
            if (dgvDoctors == null) return;
            
            try
            {
                var doctors = DoctorDAL.GetAllDoctors();
                dgvDoctors.Rows.Clear();
                foreach (var doctor in doctors)
                {
                    if (doctor.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        doctor.Specialty.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        dgvDoctors.Rows.Add(
                            doctor.DoctorID,
                            doctor.FullName,
                            doctor.Specialty,
                            doctor.Availability
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchDoctors(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) || dgvDoctors == null) return;
            
            try
            {
                var doctors = DoctorDAL.GetAllDoctors()
                    .Where(d => d.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                               d.Specialty.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                
                dgvDoctors.Rows.Clear();
                
                if (!doctors.Any())
                {
                    MessageBox.Show("No doctors found matching your search criteria.", "No Results", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                foreach (var doctor in doctors)
                {
                    if (doctor.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        doctor.Specialty.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        dgvDoctors.Rows.Add(
                            doctor.DoctorID,
                            doctor.FullName,
                            doctor.Specialty,
                            doctor.Availability
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
