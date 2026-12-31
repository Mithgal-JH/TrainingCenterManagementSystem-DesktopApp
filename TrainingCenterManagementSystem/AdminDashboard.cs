using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagementSystem.Database;
using TrainingCenterManagementSystem.Models;
using TrainingCenterManagementSystem.Services;

namespace TrainingCenterManagementSystem
{
    public partial class AdminDashboard : Form
    {
        private readonly AdminService _adminService;
        private List<Trainer> _trainers = new List<Trainer>();

        internal AdminDashboard(TrainingCenterDbContext context)
        {
            InitializeComponent();
            _adminService = new AdminService(context);
            PremiumUi.ApplyDashboardStyle(
                this,
                adminTabs,
                dashboardHeaderPanel,
                dashboardTitleLabel,
                new string[] { "Secretaries", "Trainers", "Courses", "Reports" });

            logoutButton.Click += LogoutButton_Click;
            addSecretaryButton.Click += AddSecretaryButton_Click;
            editSecretaryButton.Click += EditSecretaryButton_Click;
            deleteSecretaryButton.Click += DeleteSecretaryButton_Click;
            secretarySearchTextBox.TextChanged += SecretarySearchTextBox_TextChanged;
            secretariesDataGridView.SelectionChanged += SecretariesDataGridView_SelectionChanged;
            addTrainerButton.Click += AddTrainerButton_Click;
            editTrainerButton.Click += EditTrainerButton_Click;
            deleteTrainerButton.Click += DeleteTrainerButton_Click;
            trainerSearchTextBox.TextChanged += TrainerSearchTextBox_TextChanged;
            trainersDataGridView.SelectionChanged += TrainersDataGridView_SelectionChanged;
            addCourseButton.Click += AddCourseButton_Click;
            editCourseButton.Click += EditCourseButton_Click;
            deleteCourseButton.Click += DeleteCourseButton_Click;
            courseSearchTextBox.TextChanged += CourseSearchTextBox_TextChanged;
            coursesDataGridView.SelectionChanged += CoursesDataGridView_SelectionChanged;
            adminTabs.SelectedIndexChanged += AdminTabs_SelectedIndexChanged;

            secretaryNameColumn.DataPropertyName = nameof(Secretary.Name);
            secretaryAddressColumn.DataPropertyName = nameof(Secretary.Address);
            secretaryUsernameColumn.DataPropertyName = nameof(Secretary.Username);
            secretariesDataGridView.AutoGenerateColumns = false;
            UiFactory.StyleGrid(secretariesDataGridView);

            courseNameColumn.DataPropertyName = nameof(Course.Title);
            courseDescriptionColumn.DataPropertyName = nameof(Course.Description);
            courseFeeColumn.DataPropertyName = nameof(Course.Fee);
            courseTrainerColumn.DataPropertyName = nameof(CourseGridRow.TrainerName);
            coursesDataGridView.AutoGenerateColumns = false;
            coursesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            coursesDataGridView.MultiSelect = false;
            trainerNameColumn.DataPropertyName = nameof(Trainer.Name);
            trainerAddressColumn.DataPropertyName = nameof(Trainer.Address);
            trainerSalaryColumn.DataPropertyName = nameof(Trainer.Salary);
            trainerCourseNameColumn.DataPropertyName = nameof(Course.Title);
            trainerCourseDescriptionColumn.DataPropertyName = nameof(Course.Description);
            trainersDataGridView.AutoGenerateColumns = false;
            trainerCoursesDataGridView.AutoGenerateColumns = false;
            reportRegistrationCourseColumn.DataPropertyName = nameof(CourseRegistrationReport.CourseTitle);
            reportTraineeCountColumn.DataPropertyName = nameof(CourseRegistrationReport.RegisteredTrainees);
            reportPaymentCourseColumn.DataPropertyName = nameof(CoursePaymentReport.CourseTitle);
            reportPaymentTotalColumn.DataPropertyName = nameof(CoursePaymentReport.TotalPayments);
            traineesPerCourseDataGridView.AutoGenerateColumns = false;
            paymentsPerCourseDataGridView.AutoGenerateColumns = false;

            LoadSecretaries();
            LoadTrainers();
            LoadCourses();
        }

        private void LoadSecretaries()
        {
            try
            {
                List<Secretary> secretaries = _adminService.GetSecretaries(secretarySearchTextBox.Text.Trim());
                secretariesDataGridView.DataSource = null;
                secretariesDataGridView.DataSource = secretaries;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Couldn't load secretaries from the database. {ex.Message}",
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddSecretaryButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetSecretaryFields(
                out string name,
                out string address,
                out string username,
                out string password,
                passwordRequired: true))
            {
                return;
            }

            try
            {
                _adminService.AddSecretary(name, address, username, password);
                LoadSecretaries();
                ClearSecretaryFields();
                MessageBox.Show("Secretary added.", "Secretary Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowSecretaryError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowSecretaryError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowSecretaryError($"Couldn't add the secretary. {ex.GetBaseException().Message}");
            }
        }

        private void EditSecretaryButton_Click(object? sender, EventArgs e)
        {
            Secretary? secretary = GetSelectedSecretary();
            if (secretary == null)
            {
                ShowSecretaryError("Select a secretary to edit.");
                return;
            }

            if (!TryGetSecretaryFields(
                out string name,
                out string address,
                out string username,
                out string password,
                passwordRequired: false))
            {
                return;
            }

            try
            {
                _adminService.UpdateSecretary(secretary.Id, name, address, username, password);
                LoadSecretaries();
                ClearSecretaryFields();
                MessageBox.Show("Secretary updated.", "Secretary Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowSecretaryError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowSecretaryError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowSecretaryError($"Couldn't update the secretary. {ex.GetBaseException().Message}");
            }
        }

        private void DeleteSecretaryButton_Click(object? sender, EventArgs e)
        {
            Secretary? secretary = GetSelectedSecretary();
            if (secretary == null)
            {
                ShowSecretaryError("Select a secretary to delete.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Delete secretary '{secretary.Name}'?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _adminService.DeleteSecretary(secretary.Id);
                LoadSecretaries();
                ClearSecretaryFields();
                MessageBox.Show("Secretary deleted.", "Secretary Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowSecretaryError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowSecretaryError($"Couldn't delete the secretary. {ex.GetBaseException().Message}");
            }
        }

        private bool TryGetSecretaryFields(
            out string name,
            out string address,
            out string username,
            out string password,
            bool passwordRequired)
        {
            name = secretaryNameTextBox.Text.Trim();
            address = secretaryAddressTextBox.Text.Trim();
            username = secretaryUsernameTextBox.Text.Trim();
            password = secretaryPasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(username) ||
                (passwordRequired && string.IsNullOrWhiteSpace(password)))
            {
                ShowSecretaryError(passwordRequired
                    ? "Please enter a name, address, username, and password."
                    : "Please enter a name, address, and username.");
                return false;
            }

            return true;
        }

        private Secretary? GetSelectedSecretary()
        {
            if (secretariesDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return secretariesDataGridView.SelectedRows[0].DataBoundItem as Secretary;
        }

        private void SecretariesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            Secretary? secretary = GetSelectedSecretary();
            if (secretary == null)
            {
                return;
            }

            secretaryNameTextBox.Text = secretary.Name;
            secretaryAddressTextBox.Text = secretary.Address;
            secretaryUsernameTextBox.Text = secretary.Username;
            secretaryPasswordTextBox.Clear();
        }

        private void SecretarySearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadSecretaries();
        }

        private void ClearSecretaryFields()
        {
            secretaryNameTextBox.Clear();
            secretaryAddressTextBox.Clear();
            secretaryUsernameTextBox.Clear();
            secretaryPasswordTextBox.Clear();
        }

        private void LoadTrainers()
        {
            try
            {
                _trainers = _adminService.GetTrainers();
                BindCourseTrainerOptions();
                DisplayFilteredTrainers();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"Couldn't load trainers from the database. {ex.Message}",
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    $"Couldn't load trainers. {ex.Message}",
                    "Trainer Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayFilteredTrainers()
        {
            try
            {
                string searchText = trainerSearchTextBox.Text.Trim();
                List<Trainer> trainers = _adminService.GetTrainers(searchText);

                trainersDataGridView.DataSource = null;
                trainersDataGridView.DataSource = trainers;
            }
            catch (SqlException ex)
            {
                ShowTrainerError($"Couldn't load trainers from the database. {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                ShowTrainerError($"Couldn't load trainers. {ex.Message}");
            }
        }

        private void AdminTabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (adminTabs.SelectedTab == reportsTabPage)
            {
                LoadReports();
            }
        }

        private void LoadReports()
        {
            reportTotalsSummaryLabel.Text = "Report totals are unavailable.";
            traineesPerCourseDataGridView.DataSource = null;
            paymentsPerCourseDataGridView.DataSource = null;
            highestRegistrationsSummaryLabel.Text = "Course with the highest number of registered trainees: —";

            try
            {
                AdminReportData reports = _adminService.GetReports();
                reportTotalsSummaryLabel.Text =
                    $"Secretaries: {reports.SecretaryCount}   |   Trainers: {reports.TrainerCount}   |   Courses: {reports.CourseCount}   |   Trainees: {reports.TraineeCount}{Environment.NewLine}" +
                    $"Training groups: {reports.TrainingGroupCount}   |   Registrations: {reports.RegistrationCount}   |   Payments collected: {reports.TotalPaymentsCollected.ToString("C", CultureInfo.CurrentCulture)}";
                traineesPerCourseDataGridView.DataSource = reports.RegistrationsByCourse;
                paymentsPerCourseDataGridView.DataSource = reports.PaymentsByCourse;
                if (reports.HighestRegistrationCourseTitle == null)
                {
                    highestRegistrationsSummaryLabel.Text = "Course with the highest number of registered trainees: No registered trainees yet.";
                }
                else
                {
                    highestRegistrationsSummaryLabel.Text =
                        $"Course with the highest number of registered trainees: {reports.HighestRegistrationCourseTitle} ({reports.HighestRegistrationTraineeCount})";
                }
            }
            catch (SqlException ex)
            {
                ShowReportError($"Couldn't load reports from the database. {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                ShowReportError($"Couldn't load reports. {ex.Message}");
            }
        }

        private void LoadCourses()
        {
            try
            {
                DisplayFilteredCourses();
            }
            catch (SqlException ex)
            {
                ShowCourseError($"Couldn't load courses from the database. {ex.Message}", MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                ShowCourseError($"Couldn't load courses. {ex.Message}", MessageBoxIcon.Error);
            }
        }

        private void BindCourseTrainerOptions()
        {
            assignedTrainerComboBox.DataSource = null;
            assignedTrainerComboBox.DisplayMember = nameof(Trainer.Name);
            assignedTrainerComboBox.ValueMember = nameof(Trainer.Id);
            assignedTrainerComboBox.DataSource = _trainers;
            assignedTrainerComboBox.SelectedIndex = -1;
        }

        private void DisplayFilteredCourses()
        {
            try
            {
                string searchText = courseSearchTextBox.Text.Trim();
                List<Course> courses = _adminService.GetCourses(searchText);

                List<CourseGridRow> rows = new List<CourseGridRow>();
                foreach (Course course in courses)
                {
                    string trainerName = string.Empty;
                    if (course.Trainer != null)
                    {
                        trainerName = course.Trainer.Name;
                    }

                    CourseGridRow row = new CourseGridRow();
                    row.Course = course;
                    row.Title = course.Title;
                    row.Description = course.Description;
                    row.Fee = course.Fee;
                    row.TrainerName = trainerName;
                    rows.Add(row);
                }

                coursesDataGridView.DataSource = null;
                coursesDataGridView.DataSource = rows;
            }
            catch (SqlException ex)
            {
                ShowCourseError($"Couldn't load courses from the database. {ex.Message}", MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                ShowCourseError($"Couldn't load courses. {ex.Message}", MessageBoxIcon.Error);
            }
        }

        private Course? GetSelectedCourse()
        {
            if (coursesDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            CourseGridRow? row = coursesDataGridView.SelectedRows[0].DataBoundItem as CourseGridRow;
            if (row == null)
            {
                return null;
            }

            return row.Course;
        }

        private void CoursesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            Course? course = GetSelectedCourse();
            if (course == null)
            {
                return;
            }

            courseTitleTextBox.Text = course.Title;
            courseDescriptionTextBox.Text = course.Description;
            courseFeeTextBox.Text = course.Fee.ToString(CultureInfo.CurrentCulture);
            assignedTrainerComboBox.SelectedValue = course.TrainerId;
        }

        private void CourseSearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            DisplayFilteredCourses();
        }

        private bool TryGetCourseFields(out string title, out string description, out decimal fee, out int trainerId)
        {
            title = courseTitleTextBox.Text.Trim();
            description = courseDescriptionTextBox.Text.Trim();
            string feeText = courseFeeTextBox.Text.Trim();
            fee = 0;
            trainerId = 0;

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(feeText))
            {
                ShowCourseError("Please enter a course title, description, and fee.");
                return false;
            }

            if (!decimal.TryParse(feeText, NumberStyles.Number, CultureInfo.CurrentCulture, out fee) || fee < 0)
            {
                ShowCourseError("Enter a valid course fee of zero or more.");
                return false;
            }

            object? selectedTrainerValue = assignedTrainerComboBox.SelectedValue;
            if (!(selectedTrainerValue is int))
            {
                ShowCourseError("Select a valid trainer for this course.");
                return false;
            }

            int selectedTrainerId = (int)selectedTrainerValue;
            bool trainerExists = _trainers.Any(trainer => trainer.Id == selectedTrainerId);
            if (!trainerExists)
            {
                ShowCourseError("Select a valid trainer for this course.");
                return false;
            }

            trainerId = selectedTrainerId;
            return true;
        }

        private void AddCourseButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetCourseFields(out string title, out string description, out decimal fee, out int trainerId))
            {
                return;
            }

            try
            {
                _adminService.AddCourse(title, description, fee, trainerId);
                LoadCourses();
                ClearCourseFields();
                MessageBox.Show("Course added.", "Course Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowCourseError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowCourseError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowCourseError($"Couldn't add the course. {ex.GetBaseException().Message}");
            }
            catch (SqlException ex)
            {
                ShowCourseError($"Couldn't add the course. {ex.Message}");
            }
        }

        private void EditCourseButton_Click(object? sender, EventArgs e)
        {
            Course? course = GetSelectedCourse();
            if (course == null)
            {
                ShowCourseError("Select a course to edit.");
                return;
            }

            if (!TryGetCourseFields(out string title, out string description, out decimal fee, out int trainerId))
            {
                return;
            }

            try
            {
                _adminService.UpdateCourse(course.CourseId, title, description, fee, trainerId);
                LoadCourses();
                ClearCourseFields();
                MessageBox.Show("Course updated.", "Course Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowCourseError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowCourseError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowCourseError($"Couldn't update the course. {ex.GetBaseException().Message}");
            }
            catch (SqlException ex)
            {
                ShowCourseError($"Couldn't update the course. {ex.Message}");
            }
        }

        private void DeleteCourseButton_Click(object? sender, EventArgs e)
        {
            Course? course = GetSelectedCourse();
            if (course == null)
            {
                ShowCourseError("Select a course to delete.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Delete course '{course.Title}'?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _adminService.DeleteCourse(course.CourseId);
                LoadCourses();
                ClearCourseFields();
                MessageBox.Show("Course deleted.", "Course Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowCourseError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowCourseError($"Couldn't delete the course because it has related records. {ex.GetBaseException().Message}");
            }
            catch (SqlException ex)
            {
                ShowCourseError($"Couldn't delete the course. {ex.Message}");
            }
        }

        private void AddTrainerButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetTrainerFields(out string name, out string address, out decimal salary))
            {
                return;
            }

            try
            {
                _adminService.AddTrainer(name, address, salary);
                LoadTrainers();
                ClearTrainerFields();
                MessageBox.Show("Trainer added.", "Trainer Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowTrainerError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowTrainerError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowTrainerError($"Couldn't add the trainer. {ex.GetBaseException().Message}");
            }
        }

        private void EditTrainerButton_Click(object? sender, EventArgs e)
        {
            Trainer? trainer = GetSelectedTrainer();
            if (trainer == null)
            {
                ShowTrainerError("Select a trainer to edit.");
                return;
            }

            if (!TryGetTrainerFields(out string name, out string address, out decimal salary))
            {
                return;
            }

            try
            {
                _adminService.UpdateTrainer(trainer.Id, name, address, salary);
                LoadTrainers();
                ClearTrainerFields();
                MessageBox.Show("Trainer updated.", "Trainer Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowTrainerError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowTrainerError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowTrainerError($"Couldn't update the trainer. {ex.GetBaseException().Message}");
            }
        }

        private void DeleteTrainerButton_Click(object? sender, EventArgs e)
        {
            Trainer? trainer = GetSelectedTrainer();
            if (trainer == null)
            {
                ShowTrainerError("Select a trainer to delete.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Delete trainer '{trainer.Name}'?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _adminService.DeleteTrainer(trainer.Id);
                LoadTrainers();
                ClearTrainerFields();
                MessageBox.Show("Trainer deleted.", "Trainer Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowTrainerError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowTrainerError($"Couldn't delete the trainer. {ex.GetBaseException().Message}");
            }
        }

        private bool TryGetTrainerFields(out string name, out string address, out decimal salary)
        {
            name = trainerNameTextBox.Text.Trim();
            address = trainerAddressTextBox.Text.Trim();
            string salaryText = trainerSalaryTextBox.Text.Trim();
            salary = 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(salaryText))
            {
                ShowTrainerError("Please enter the trainer's name, address, and salary.");
                return false;
            }

            if (!decimal.TryParse(salaryText, NumberStyles.Number, CultureInfo.CurrentCulture, out salary) || salary < 0)
            {
                ShowTrainerError("Enter a valid salary of zero or more.");
                return false;
            }

            return true;
        }

        private Trainer? GetSelectedTrainer()
        {
            if (trainersDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return trainersDataGridView.SelectedRows[0].DataBoundItem as Trainer;
        }

        private void TrainersDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            Trainer? trainer = GetSelectedTrainer();
            if (trainer == null)
            {
                trainerCoursesDataGridView.DataSource = null;
                return;
            }

            trainerNameTextBox.Text = trainer.Name;
            trainerAddressTextBox.Text = trainer.Address;
            trainerSalaryTextBox.Text = trainer.Salary.ToString(CultureInfo.CurrentCulture);

            try
            {
                trainerCoursesDataGridView.DataSource = _adminService.GetTrainerCourses(trainer.Id);
            }
            catch (SqlException ex)
            {
                trainerCoursesDataGridView.DataSource = null;
                ShowTrainerError($"Couldn't load the trainer's courses from the database. {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                trainerCoursesDataGridView.DataSource = null;
                ShowTrainerError($"Couldn't load the trainer's courses. {ex.Message}");
            }
        }

        private void TrainerSearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            DisplayFilteredTrainers();
        }

        private void ClearTrainerFields()
        {
            trainersDataGridView.ClearSelection();
            trainerNameTextBox.Clear();
            trainerAddressTextBox.Clear();
            trainerSalaryTextBox.Clear();
            trainerCoursesDataGridView.DataSource = null;
        }

        private void ClearCourseFields()
        {
            coursesDataGridView.ClearSelection();
            courseTitleTextBox.Clear();
            courseDescriptionTextBox.Clear();
            courseFeeTextBox.Clear();
            assignedTrainerComboBox.SelectedIndex = -1;
        }

        private static void ShowCourseError(string message, MessageBoxIcon icon = MessageBoxIcon.Warning)
        {
            MessageBox.Show(message, "Course Management", MessageBoxButtons.OK, icon);
        }

        private static void ShowReportError(string message)
        {
            MessageBox.Show(message, "Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private class CourseGridRow
        {
            public Course? Course { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Fee { get; set; }
            public string TrainerName { get; set; } = string.Empty;
        }

        private static void ShowTrainerError(string message)
        {
            MessageBox.Show(message, "Trainer Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowSecretaryError(string message)
        {
            MessageBox.Show(message, "Secretary Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
