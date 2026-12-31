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
    public partial class SecretaryDashboard : Form
    {
        private readonly SecretaryService _secretaryService;
        private List<TrainingGroup> _allocationGroups = new List<TrainingGroup>();
        private bool _updatingTrainingGroupCourseSelection;

        internal SecretaryDashboard(TrainingCenterDbContext context)
        {
            InitializeComponent();
            _secretaryService = new SecretaryService(context);
            PremiumUi.ApplyDashboardStyle(
                this,
                secretaryTabs,
                dashboardHeaderPanel,
                dashboardTitleLabel,
                new string[] { "Trainees", "Training Groups", "Course Registration", "Group Allocation", "Payments" });

            logoutButton.Click += LogoutButton_Click;
            traineeSearchTextBox.TextChanged += TraineeSearchTextBox_TextChanged;
            editTraineeButton.Click += EditTraineeButton_Click;
            deleteTraineeButton.Click += DeleteTraineeButton_Click;
            traineesDataGridView.SelectionChanged += TraineesDataGridView_SelectionChanged;
            addTrainingGroupButton.Click += AddTrainingGroupButton_Click;
            editTrainingGroupButton.Click += EditTrainingGroupButton_Click;
            deleteTrainingGroupButton.Click += DeleteTrainingGroupButton_Click;
            groupCourseComboBox.SelectedIndexChanged += GroupCourseComboBox_SelectedIndexChanged;
            trainingGroupsDataGridView.SelectionChanged += TrainingGroupsDataGridView_SelectionChanged;
            registrationCourseComboBox.SelectedIndexChanged += RegistrationCourseComboBox_SelectedIndexChanged;
            registerTraineeButton.Click += RegisterTraineeButton_Click;
            allocationCourseComboBox.SelectedIndexChanged += AllocationCourseComboBox_SelectedIndexChanged;
            allocationGroupComboBox.SelectedIndexChanged += AllocationGroupComboBox_SelectedIndexChanged;
            assignTraineeButton.Click += AssignTraineeButton_Click;
            removeTraineeButton.Click += RemoveTraineeButton_Click;
            paymentTraineeComboBox.SelectedIndexChanged += PaymentTraineeComboBox_SelectedIndexChanged;
            paymentRegistrationComboBox.SelectedIndexChanged += PaymentRegistrationComboBox_SelectedIndexChanged;
            recordPaymentButton.Click += RecordPaymentButton_Click;

            ConfigureGrid(traineesDataGridView);
            ConfigureGrid(traineeCoursesDataGridView);
            ConfigureGrid(traineeTrainingGroupsDataGridView);
            ConfigureGrid(trainingGroupsDataGridView);
            ConfigureGrid(courseRegistrationsDataGridView);
            ConfigureGrid(unassignedTraineesDataGridView);
            ConfigureGrid(assignedTraineesDataGridView);
            ConfigureGrid(paymentHistoryDataGridView);

            LoadTrainees();
            LoadTraineeOptions();
            LoadCourses();
            LoadTrainingGroups();
            LoadRegistrations();
            LoadPaymentHistory();
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadTrainees()
        {
            try
            {
                List<Trainee> trainees = _secretaryService.GetTrainees(traineeSearchTextBox.Text.Trim());
                traineesDataGridView.Rows.Clear();

                foreach (Trainee trainee in trainees)
                {
                    int rowIndex = traineesDataGridView.Rows.Add(trainee.Name, trainee.Address, trainee.Phone);
                    traineesDataGridView.Rows[rowIndex].Tag = trainee;
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load trainees from the database. " + ex.Message);
            }
        }

        private void LoadTraineeOptions()
        {
            try
            {
                List<Trainee> trainees = _secretaryService.GetTrainees();
                registrationTraineeComboBox.DataSource = null;
                registrationTraineeComboBox.DisplayMember = nameof(Trainee.Name);
                registrationTraineeComboBox.ValueMember = nameof(Trainee.Id);
                registrationTraineeComboBox.DataSource = new List<Trainee>(trainees);
                registrationTraineeComboBox.SelectedIndex = -1;

                paymentTraineeComboBox.DataSource = null;
                paymentTraineeComboBox.DisplayMember = nameof(Trainee.Name);
                paymentTraineeComboBox.ValueMember = nameof(Trainee.Id);
                paymentTraineeComboBox.DataSource = new List<Trainee>(trainees);
                paymentTraineeComboBox.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load trainees for registration or payments. " + ex.Message);
            }
        }

        private void LoadCourses()
        {
            try
            {
                List<Course> courses = _secretaryService.GetCourses();

                groupCourseComboBox.DataSource = null;
                groupCourseComboBox.DisplayMember = nameof(Course.Title);
                groupCourseComboBox.ValueMember = nameof(Course.CourseId);
                groupCourseComboBox.DataSource = new List<Course>(courses);
                groupCourseComboBox.SelectedIndex = -1;

                registrationCourseComboBox.DataSource = null;
                registrationCourseComboBox.DisplayMember = nameof(Course.Title);
                registrationCourseComboBox.ValueMember = nameof(Course.CourseId);
                registrationCourseComboBox.DataSource = new List<Course>(courses);
                registrationCourseComboBox.SelectedIndex = -1;

                allocationCourseComboBox.DataSource = null;
                allocationCourseComboBox.DisplayMember = nameof(Course.Title);
                allocationCourseComboBox.ValueMember = nameof(Course.CourseId);
                allocationCourseComboBox.DataSource = new List<Course>(courses);
                allocationCourseComboBox.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load courses from the database. " + ex.Message);
            }
        }

        private void LoadTrainingGroups()
        {
            int? courseId = null;
            if (TryGetSelectedId(groupCourseComboBox, out int selectedCourseId))
            {
                courseId = selectedCourseId;
            }

            try
            {
                List<TrainingGroup> groups = _secretaryService.GetTrainingGroups(courseId);
                trainingGroupsDataGridView.Rows.Clear();

                foreach (TrainingGroup group in groups)
                {
                    int rowIndex = trainingGroupsDataGridView.Rows.Add(
                        group.Course.Title,
                        group.Time,
                        group.Room);
                    trainingGroupsDataGridView.Rows[rowIndex].Tag = group;
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load training groups from the database. " + ex.Message);
            }
        }

        private void LoadRegistrations()
        {
            int? courseId = null;
            if (TryGetSelectedId(registrationCourseComboBox, out int selectedCourseId))
            {
                courseId = selectedCourseId;
            }

            try
            {
                List<Registration> registrations = _secretaryService.GetRegistrations(courseId);
                courseRegistrationsDataGridView.Rows.Clear();

                foreach (Registration registration in registrations)
                {
                    courseRegistrationsDataGridView.Rows.Add(
                        registration.Trainee.Name,
                        registration.Course.Title,
                        registration.RegistrationDate.ToShortDateString());
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load registrations from the database. " + ex.Message);
            }
        }

        private void LoadTraineeRegistrations(int traineeId)
        {
            try
            {
                List<Registration> registrations = _secretaryService.GetRegistrationsForTrainee(traineeId);
                traineeCoursesDataGridView.Rows.Clear();

                foreach (Registration registration in registrations)
                {
                    traineeCoursesDataGridView.Rows.Add(
                        registration.Course.Title,
                        registration.RegistrationDate.ToShortDateString());
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load the trainee's course registrations. " + ex.Message);
            }
        }

        private void LoadTraineeTrainingGroups(int traineeId)
        {
            try
            {
                List<TrainingGroup> groups = _secretaryService.GetTrainingGroupsForTrainee(traineeId);
                traineeTrainingGroupsDataGridView.Rows.Clear();

                foreach (TrainingGroup group in groups)
                {
                    traineeTrainingGroupsDataGridView.Rows.Add(
                        group.Course.Title,
                        group.Time,
                        group.Room);
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load the trainee's training groups. " + ex.Message);
            }
        }

        private void LoadPaymentHistory()
        {
            paymentHistoryDataGridView.Rows.Clear();
            if (!TryGetSelectedId(paymentTraineeComboBox, out int traineeId) ||
                !TryGetSelectedId(paymentRegistrationComboBox, out int courseId))
            {
                return;
            }

            try
            {
                List<Payment> payments = _secretaryService.GetPaymentsForTrainee(traineeId, courseId);
                foreach (Payment payment in payments)
                {
                    paymentHistoryDataGridView.Rows.Add(
                        payment.PaymentDate.ToShortDateString(),
                        payment.Amount.ToString("C", CultureInfo.CurrentCulture),
                        payment.Registration.Course.Title,
                        payment.Registration.Trainee.Name);
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load payment history from the database. " + ex.Message);
            }
        }

        private void LoadAllocationGroups()
        {
            allocationGroupComboBox.Items.Clear();
            _allocationGroups.Clear();
            assignedTraineesDataGridView.Rows.Clear();
            unassignedTraineesDataGridView.Rows.Clear();

            if (!TryGetSelectedId(allocationCourseComboBox, out int courseId))
            {
                return;
            }

            try
            {
                _allocationGroups = _secretaryService.GetTrainingGroups(courseId);
                foreach (TrainingGroup group in _allocationGroups)
                {
                    allocationGroupComboBox.Items.Add(group.Time + " - " + group.Room);
                }

                if (allocationGroupComboBox.Items.Count > 0)
                {
                    allocationGroupComboBox.SelectedIndex = 0;
                }

                LoadUnassignedTrainees(courseId);
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load training groups for allocation. " + ex.Message);
            }
        }

        private void LoadUnassignedTrainees(int courseId)
        {
            try
            {
                List<Trainee> trainees = _secretaryService.GetUnassignedTrainees(courseId);
                unassignedTraineesDataGridView.Rows.Clear();

                Course? course = allocationCourseComboBox.SelectedItem as Course;
                string courseTitle = "";
                if (course != null)
                {
                    courseTitle = course.Title;
                }

                foreach (Trainee trainee in trainees)
                {
                    int rowIndex = unassignedTraineesDataGridView.Rows.Add(trainee.Name, courseTitle);
                    unassignedTraineesDataGridView.Rows[rowIndex].Tag = trainee;
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load unassigned trainees. " + ex.Message);
            }
        }

        private void LoadAssignedTrainees()
        {
            assignedTraineesDataGridView.Rows.Clear();
            if (allocationGroupComboBox.SelectedIndex < 0 ||
                allocationGroupComboBox.SelectedIndex >= _allocationGroups.Count)
            {
                return;
            }

            TrainingGroup group = _allocationGroups[allocationGroupComboBox.SelectedIndex];
            try
            {
                List<Trainee> trainees = _secretaryService.GetAssignedTrainees(group.GroupId);
                foreach (Trainee trainee in trainees)
                {
                    int rowIndex = assignedTraineesDataGridView.Rows.Add(
                        trainee.Name,
                        group.Course.Title + " / " + group.Time + " / " + group.Room);
                    assignedTraineesDataGridView.Rows[rowIndex].Tag = trainee;
                }
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load assigned trainees. " + ex.Message);
            }
        }

        private void AddTraineeButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetTraineeFields(out string name, out string address, out string phone))
            {
                return;
            }

            try
            {
                _secretaryService.AddTrainee(name, address, phone);
                LoadTrainees();
                LoadTraineeOptions();
                ClearTraineeFields();
                MessageBox.Show("Trainee added.", "Trainee Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't add the trainee. " + ex.GetBaseException().Message);
            }
        }

        private void addTraineeButton_Click(object? sender, EventArgs e)
        {
            AddTraineeButton_Click(sender, e);
        }

        private void EditTraineeButton_Click(object? sender, EventArgs e)
        {
            Trainee? trainee = GetSelectedTrainee();
            if (trainee == null)
            {
                ShowError("Select a trainee to edit.");
                return;
            }

            if (!TryGetTraineeFields(out string name, out string address, out string phone))
            {
                return;
            }

            try
            {
                _secretaryService.UpdateTrainee(trainee.Id, name, address, phone);
                LoadTrainees();
                LoadTraineeOptions();
                ClearTraineeFields();
                MessageBox.Show("Trainee updated.", "Trainee Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't update the trainee. " + ex.GetBaseException().Message);
            }
        }

        private void DeleteTraineeButton_Click(object? sender, EventArgs e)
        {
            Trainee? trainee = GetSelectedTrainee();
            if (trainee == null)
            {
                ShowError("Select a trainee to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete trainee '" + trainee.Name + "'?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _secretaryService.DeleteTrainee(trainee.Id);
                LoadTrainees();
                LoadTraineeOptions();
                ClearTraineeFields();
                MessageBox.Show("Trainee deleted.", "Trainee Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't delete the trainee. " + ex.GetBaseException().Message);
            }
        }

        private bool TryGetTraineeFields(out string name, out string address, out string phone)
        {
            name = traineeNameTextBox.Text.Trim();
            address = traineeAddressTextBox.Text.Trim();
            phone = traineePhoneTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ShowError("Please enter the trainee's name, address, and phone.");
                return false;
            }

            return true;
        }

        private Trainee? GetSelectedTrainee()
        {
            if (traineesDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return traineesDataGridView.SelectedRows[0].Tag as Trainee;
        }

        private void TraineesDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            Trainee? trainee = GetSelectedTrainee();
            if (trainee == null)
            {
                traineeCoursesDataGridView.Rows.Clear();
                traineeTrainingGroupsDataGridView.Rows.Clear();
                return;
            }

            traineeNameTextBox.Text = trainee.Name;
            traineeAddressTextBox.Text = trainee.Address;
            traineePhoneTextBox.Text = trainee.Phone;
            LoadTraineeRegistrations(trainee.Id);
            LoadTraineeTrainingGroups(trainee.Id);
        }

        private void TraineeSearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadTrainees();
        }

        private void ClearTraineeFields()
        {
            traineesDataGridView.ClearSelection();
            traineeNameTextBox.Clear();
            traineeAddressTextBox.Clear();
            traineePhoneTextBox.Clear();
            traineeCoursesDataGridView.Rows.Clear();
            traineeTrainingGroupsDataGridView.Rows.Clear();
        }

        private void AddTrainingGroupButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetTrainingGroupFields(out int courseId, out string time, out string room))
            {
                return;
            }

            try
            {
                _secretaryService.AddTrainingGroup(courseId, time, room);
                LoadTrainingGroups();
                ClearTrainingGroupFields();
                MessageBox.Show("Training group added.", "Training Group Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't add the training group. " + ex.GetBaseException().Message);
            }
        }

        private void EditTrainingGroupButton_Click(object? sender, EventArgs e)
        {
            TrainingGroup? group = GetSelectedTrainingGroup();
            if (group == null)
            {
                ShowError("Select a training group to edit.");
                return;
            }

            if (!TryGetTrainingGroupFields(out int courseId, out string time, out string room))
            {
                return;
            }

            try
            {
                _secretaryService.UpdateTrainingGroup(group.GroupId, courseId, time, room);
                LoadTrainingGroups();
                ClearTrainingGroupFields();
                MessageBox.Show("Training group updated.", "Training Group Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't update the training group. " + ex.GetBaseException().Message);
            }
        }

        private void DeleteTrainingGroupButton_Click(object? sender, EventArgs e)
        {
            TrainingGroup? group = GetSelectedTrainingGroup();
            if (group == null)
            {
                ShowError("Select a training group to delete.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete the training group for '" + group.Course.Title + "'?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _secretaryService.DeleteTrainingGroup(group.GroupId);
                LoadTrainingGroups();
                ClearTrainingGroupFields();
                MessageBox.Show("Training group deleted.", "Training Group Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't delete the training group. " + ex.GetBaseException().Message);
            }
        }

        private bool TryGetTrainingGroupFields(out int courseId, out string time, out string room)
        {
            courseId = 0;
            time = trainingTimeTextBox.Text.Trim();
            room = trainingRoomTextBox.Text.Trim();

            if (!TryGetSelectedId(groupCourseComboBox, out courseId))
            {
                ShowError("Select a course for the training group.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(time) || string.IsNullOrWhiteSpace(room))
            {
                ShowError("Please enter a training time and room.");
                return false;
            }

            return true;
        }

        private TrainingGroup? GetSelectedTrainingGroup()
        {
            if (trainingGroupsDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return trainingGroupsDataGridView.SelectedRows[0].Tag as TrainingGroup;
        }

        private void GroupCourseComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_updatingTrainingGroupCourseSelection)
            {
                LoadTrainingGroups();
            }
        }

        private void TrainingGroupsDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            TrainingGroup? group = GetSelectedTrainingGroup();
            if (group == null)
            {
                return;
            }

            trainingTimeTextBox.Text = group.Time;
            trainingRoomTextBox.Text = group.Room;
            _updatingTrainingGroupCourseSelection = true;
            groupCourseComboBox.SelectedValue = group.CourseId;
            _updatingTrainingGroupCourseSelection = false;
        }

        private void ClearTrainingGroupFields()
        {
            trainingGroupsDataGridView.ClearSelection();
            groupCourseComboBox.SelectedIndex = -1;
            trainingTimeTextBox.Clear();
            trainingRoomTextBox.Clear();
        }

        private void RegistrationCourseComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadRegistrations();
        }

        private void RegisterTraineeButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(registrationTraineeComboBox, out int traineeId) ||
                !TryGetSelectedId(registrationCourseComboBox, out int courseId))
            {
                ShowError("Select a trainee and course before registering.");
                return;
            }

            try
            {
                _secretaryService.RegisterTrainee(traineeId, courseId, registrationDatePicker.Value.Date);
                LoadRegistrations();
                Trainee? selectedTrainee = GetSelectedTrainee();
                if (selectedTrainee != null && selectedTrainee.Id == traineeId)
                {
                    LoadTraineeRegistrations(traineeId);
                }

                MessageBox.Show("Trainee registered.", "Course Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't save the registration. " + ex.GetBaseException().Message);
            }
        }

        private void AllocationCourseComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadAllocationGroups();
        }

        private void AllocationGroupComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadAssignedTrainees();
        }

        private void AssignTraineeButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(allocationCourseComboBox, out int courseId) ||
                allocationGroupComboBox.SelectedIndex < 0 ||
                allocationGroupComboBox.SelectedIndex >= _allocationGroups.Count)
            {
                ShowError("Select a course and training group.");
                return;
            }

            Trainee? trainee = null;
            if (unassignedTraineesDataGridView.SelectedRows.Count > 0)
            {
                trainee = unassignedTraineesDataGridView.SelectedRows[0].Tag as Trainee;
            }

            if (trainee == null)
            {
                ShowError("Select a registered trainee to assign.");
                return;
            }

            TrainingGroup group = _allocationGroups[allocationGroupComboBox.SelectedIndex];
            if (group.CourseId != courseId)
            {
                ShowError("Select a group for the chosen course.");
                return;
            }

            try
            {
                _secretaryService.AssignTraineeToGroup(trainee.Id, group.GroupId);
                LoadAllocationGroups();
                Trainee? selectedTrainee = GetSelectedTrainee();
                if (selectedTrainee != null && selectedTrainee.Id == trainee.Id)
                {
                    LoadTraineeTrainingGroups(trainee.Id);
                }

                MessageBox.Show("Trainee assigned.", "Group Allocation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't assign the trainee. " + ex.GetBaseException().Message);
            }
        }

        private void RemoveTraineeButton_Click(object? sender, EventArgs e)
        {
            if (allocationGroupComboBox.SelectedIndex < 0 ||
                allocationGroupComboBox.SelectedIndex >= _allocationGroups.Count)
            {
                ShowError("Select a training group.");
                return;
            }

            Trainee? trainee = null;
            if (assignedTraineesDataGridView.SelectedRows.Count > 0)
            {
                trainee = assignedTraineesDataGridView.SelectedRows[0].Tag as Trainee;
            }

            if (trainee == null)
            {
                ShowError("Select an assigned trainee to remove.");
                return;
            }

            TrainingGroup group = _allocationGroups[allocationGroupComboBox.SelectedIndex];
            try
            {
                _secretaryService.RemoveTraineeFromGroup(trainee.Id, group.GroupId);
                LoadAllocationGroups();
                Trainee? selectedTrainee = GetSelectedTrainee();
                if (selectedTrainee != null && selectedTrainee.Id == trainee.Id)
                {
                    LoadTraineeTrainingGroups(trainee.Id);
                }

                MessageBox.Show("Trainee removed from the group.", "Group Allocation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't remove the trainee from the group. " + ex.GetBaseException().Message);
            }
        }

        private void PaymentTraineeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            paymentRegistrationComboBox.DataSource = null;
            courseFeeLabel.Text = "—";
            totalPaidLabel.Text = "—";
            remainingBalanceLabel.Text = "—";
            LoadPaymentHistory();

            if (!TryGetSelectedId(paymentTraineeComboBox, out int traineeId))
            {
                return;
            }

            try
            {
                List<Course> courses = _secretaryService.GetCoursesForTrainee(traineeId);
                paymentRegistrationComboBox.DisplayMember = nameof(Course.Title);
                paymentRegistrationComboBox.ValueMember = nameof(Course.CourseId);
                paymentRegistrationComboBox.DataSource = courses;
                paymentRegistrationComboBox.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load the trainee's registrations. " + ex.Message);
            }
        }

        private void PaymentRegistrationComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadPaymentHistory();
            UpdatePaymentSummary();
        }

        private void UpdatePaymentSummary()
        {
            courseFeeLabel.Text = "—";
            totalPaidLabel.Text = "—";
            remainingBalanceLabel.Text = "—";

            if (!TryGetSelectedId(paymentTraineeComboBox, out int traineeId) ||
                !TryGetSelectedId(paymentRegistrationComboBox, out int courseId))
            {
                return;
            }

            try
            {
                Registration? registration = _secretaryService.GetRegistration(traineeId, courseId);
                if (registration == null)
                {
                    return;
                }

                decimal totalPaid = _secretaryService.GetTotalPaid(traineeId, courseId);
                decimal remainingBalance = registration.Course.Fee - totalPaid;
                courseFeeLabel.Text = registration.Course.Fee.ToString("C", CultureInfo.CurrentCulture);
                totalPaidLabel.Text = totalPaid.ToString("C", CultureInfo.CurrentCulture);
                remainingBalanceLabel.Text = remainingBalance.ToString("C", CultureInfo.CurrentCulture);
            }
            catch (SqlException ex)
            {
                ShowError("Couldn't load payment totals. " + ex.Message);
            }
        }

        private void RecordPaymentButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(paymentTraineeComboBox, out int traineeId) ||
                !TryGetSelectedId(paymentRegistrationComboBox, out int courseId))
            {
                ShowError("Select a trainee and one of their course registrations.");
                return;
            }

            if (!decimal.TryParse(paymentAmountTextBox.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal amount) || amount <= 0)
            {
                ShowError("Enter a valid payment amount greater than zero.");
                return;
            }

            try
            {
                _secretaryService.AddPayment(traineeId, courseId, paymentDatePicker.Value.Date, amount);
                LoadPaymentHistory();
                UpdatePaymentSummary();
                paymentAmountTextBox.Clear();
                MessageBox.Show("Payment recorded.", "Payment Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                ShowError("Couldn't record the payment. " + ex.GetBaseException().Message);
            }
        }

        private bool TryGetSelectedId(ComboBox comboBox, out int id)
        {
            id = 0;
            object? selectedValue = comboBox.SelectedValue;
            if (!(selectedValue is int))
            {
                return false;
            }

            id = (int)selectedValue;
            return true;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Secretary Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
