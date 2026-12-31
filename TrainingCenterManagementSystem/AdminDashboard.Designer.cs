using System.Drawing;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel dashboardHeaderPanel;
        private Label dashboardTitleLabel;
        private Button logoutButton;
        private TabControl adminTabs;
        private TabPage secretariesTabPage;
        private TabPage trainersTabPage;
        private TabPage coursesTabPage;
        private TabPage reportsTabPage;
        private Label secretaryTabHeadingLabel;
        private Panel secretaryToolbarPanel;
        private Label secretarySearchLabel;
        private TextBox secretarySearchTextBox;
        private Label secretaryNameLabel;
        private TextBox secretaryNameTextBox;
        private Label secretaryAddressLabel;
        private TextBox secretaryAddressTextBox;
        private Label secretaryUsernameLabel;
        private TextBox secretaryUsernameTextBox;
        private Label secretaryPasswordLabel;
        private TextBox secretaryPasswordTextBox;
        private Button addSecretaryButton;
        private Button editSecretaryButton;
        private Button deleteSecretaryButton;
        private DataGridView secretariesDataGridView;
        private DataGridViewTextBoxColumn secretaryNameColumn;
        private DataGridViewTextBoxColumn secretaryAddressColumn;
        private DataGridViewTextBoxColumn secretaryUsernameColumn;
        private Label trainerTabHeadingLabel;
        private Panel trainerToolbarPanel;
        private Label trainerSearchLabel;
        private TextBox trainerSearchTextBox;
        private Label trainerNameLabel;
        private TextBox trainerNameTextBox;
        private Label trainerAddressLabel;
        private TextBox trainerAddressTextBox;
        private Label trainerSalaryLabel;
        private TextBox trainerSalaryTextBox;
        private Button addTrainerButton;
        private Button editTrainerButton;
        private Button deleteTrainerButton;
        private DataGridView trainersDataGridView;
        private DataGridViewTextBoxColumn trainerNameColumn;
        private DataGridViewTextBoxColumn trainerAddressColumn;
        private DataGridViewTextBoxColumn trainerSalaryColumn;
        private Panel trainerCoursesPanel;
        private Label trainerCoursesHeadingLabel;
        private DataGridView trainerCoursesDataGridView;
        private DataGridViewTextBoxColumn trainerCourseNameColumn;
        private DataGridViewTextBoxColumn trainerCourseDescriptionColumn;
        private Label courseTabHeadingLabel;
        private Panel courseToolbarPanel;
        private Label courseSearchLabel;
        private TextBox courseSearchTextBox;
        private Label courseTitleLabel;
        private TextBox courseTitleTextBox;
        private Label courseDescriptionLabel;
        private TextBox courseDescriptionTextBox;
        private Label courseFeeLabel;
        private TextBox courseFeeTextBox;
        private Label assignedTrainerLabel;
        private ComboBox assignedTrainerComboBox;
        private Button addCourseButton;
        private Button editCourseButton;
        private Button deleteCourseButton;
        private DataGridView coursesDataGridView;
        private DataGridViewTextBoxColumn courseNameColumn;
        private DataGridViewTextBoxColumn courseDescriptionColumn;
        private DataGridViewTextBoxColumn courseFeeColumn;
        private DataGridViewTextBoxColumn courseTrainerColumn;
        private Label reportsTabHeadingLabel;
        private SplitContainer reportsSplitContainer;
        private Label registrationsReportHeadingLabel;
        private DataGridView traineesPerCourseDataGridView;
        private DataGridViewTextBoxColumn reportRegistrationCourseColumn;
        private DataGridViewTextBoxColumn reportTraineeCountColumn;
        private Label paymentsReportHeadingLabel;
        private DataGridView paymentsPerCourseDataGridView;
        private DataGridViewTextBoxColumn reportPaymentCourseColumn;
        private DataGridViewTextBoxColumn reportPaymentTotalColumn;
        private Label reportTotalsSummaryLabel;
        private Label highestRegistrationsSummaryLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dashboardHeaderPanel = new Panel();
            logoutButton = new Button();
            dashboardTitleLabel = new Label();
            adminTabs = new TabControl();
            secretariesTabPage = new TabPage();
            secretariesDataGridView = new DataGridView();
            secretaryNameColumn = new DataGridViewTextBoxColumn();
            secretaryAddressColumn = new DataGridViewTextBoxColumn();
            secretaryUsernameColumn = new DataGridViewTextBoxColumn();
            secretaryToolbarPanel = new Panel();
            secretarySearchLabel = new Label();
            secretarySearchTextBox = new TextBox();
            secretaryNameLabel = new Label();
            secretaryNameTextBox = new TextBox();
            secretaryAddressLabel = new Label();
            secretaryAddressTextBox = new TextBox();
            secretaryUsernameLabel = new Label();
            secretaryUsernameTextBox = new TextBox();
            secretaryPasswordLabel = new Label();
            secretaryPasswordTextBox = new TextBox();
            addSecretaryButton = new Button();
            editSecretaryButton = new Button();
            deleteSecretaryButton = new Button();
            secretaryTabHeadingLabel = new Label();
            trainersTabPage = new TabPage();
            trainersDataGridView = new DataGridView();
            trainerNameColumn = new DataGridViewTextBoxColumn();
            trainerAddressColumn = new DataGridViewTextBoxColumn();
            trainerSalaryColumn = new DataGridViewTextBoxColumn();
            trainerCoursesPanel = new Panel();
            trainerCoursesDataGridView = new DataGridView();
            trainerCourseNameColumn = new DataGridViewTextBoxColumn();
            trainerCourseDescriptionColumn = new DataGridViewTextBoxColumn();
            trainerCoursesHeadingLabel = new Label();
            trainerToolbarPanel = new Panel();
            trainerSearchLabel = new Label();
            trainerSearchTextBox = new TextBox();
            trainerNameLabel = new Label();
            trainerNameTextBox = new TextBox();
            trainerAddressLabel = new Label();
            trainerAddressTextBox = new TextBox();
            trainerSalaryLabel = new Label();
            trainerSalaryTextBox = new TextBox();
            addTrainerButton = new Button();
            editTrainerButton = new Button();
            deleteTrainerButton = new Button();
            trainerTabHeadingLabel = new Label();
            coursesTabPage = new TabPage();
            coursesDataGridView = new DataGridView();
            courseNameColumn = new DataGridViewTextBoxColumn();
            courseDescriptionColumn = new DataGridViewTextBoxColumn();
            courseFeeColumn = new DataGridViewTextBoxColumn();
            courseTrainerColumn = new DataGridViewTextBoxColumn();
            courseToolbarPanel = new Panel();
            courseSearchLabel = new Label();
            courseSearchTextBox = new TextBox();
            courseTitleLabel = new Label();
            courseTitleTextBox = new TextBox();
            courseDescriptionLabel = new Label();
            courseDescriptionTextBox = new TextBox();
            courseFeeLabel = new Label();
            courseFeeTextBox = new TextBox();
            assignedTrainerLabel = new Label();
            assignedTrainerComboBox = new ComboBox();
            addCourseButton = new Button();
            editCourseButton = new Button();
            deleteCourseButton = new Button();
            courseTabHeadingLabel = new Label();
            reportsTabPage = new TabPage();
            reportsSplitContainer = new SplitContainer();
            traineesPerCourseDataGridView = new DataGridView();
            reportRegistrationCourseColumn = new DataGridViewTextBoxColumn();
            reportTraineeCountColumn = new DataGridViewTextBoxColumn();
            registrationsReportHeadingLabel = new Label();
            paymentsPerCourseDataGridView = new DataGridView();
            reportPaymentCourseColumn = new DataGridViewTextBoxColumn();
            reportPaymentTotalColumn = new DataGridViewTextBoxColumn();
            paymentsReportHeadingLabel = new Label();
            reportTotalsSummaryLabel = new Label();
            highestRegistrationsSummaryLabel = new Label();
            reportsTabHeadingLabel = new Label();
            dashboardHeaderPanel.SuspendLayout();
            adminTabs.SuspendLayout();
            secretariesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)secretariesDataGridView).BeginInit();
            secretaryToolbarPanel.SuspendLayout();
            trainersTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trainersDataGridView).BeginInit();
            trainerCoursesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trainerCoursesDataGridView).BeginInit();
            trainerToolbarPanel.SuspendLayout();
            coursesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)coursesDataGridView).BeginInit();
            courseToolbarPanel.SuspendLayout();
            reportsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportsSplitContainer).BeginInit();
            reportsSplitContainer.Panel1.SuspendLayout();
            reportsSplitContainer.Panel2.SuspendLayout();
            reportsSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)traineesPerCourseDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)paymentsPerCourseDataGridView).BeginInit();
            SuspendLayout();
            // 
            // dashboardHeaderPanel
            // 
            dashboardHeaderPanel.Controls.Add(logoutButton);
            dashboardHeaderPanel.Controls.Add(dashboardTitleLabel);
            dashboardHeaderPanel.Dock = DockStyle.Top;
            dashboardHeaderPanel.Location = new Point(0, 0);
            dashboardHeaderPanel.Name = "dashboardHeaderPanel";
            dashboardHeaderPanel.Padding = new Padding(18, 8, 18, 8);
            dashboardHeaderPanel.Size = new Size(1250, 64);
            dashboardHeaderPanel.TabIndex = 1;
            // 
            // logoutButton
            // 
            logoutButton.Dock = DockStyle.Right;
            logoutButton.Location = new Point(1122, 8);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(110, 48);
            logoutButton.TabIndex = 0;
            logoutButton.Text = "Logout";
            // 
            // dashboardTitleLabel
            // 
            dashboardTitleLabel.Dock = DockStyle.Left;
            dashboardTitleLabel.Location = new Point(18, 8);
            dashboardTitleLabel.Name = "dashboardTitleLabel";
            dashboardTitleLabel.Size = new Size(600, 48);
            dashboardTitleLabel.TabIndex = 1;
            dashboardTitleLabel.Text = "Admin Dashboard";
            dashboardTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // adminTabs
            // 
            adminTabs.Controls.Add(secretariesTabPage);
            adminTabs.Controls.Add(trainersTabPage);
            adminTabs.Controls.Add(coursesTabPage);
            adminTabs.Controls.Add(reportsTabPage);
            adminTabs.Dock = DockStyle.Fill;
            adminTabs.Location = new Point(0, 64);
            adminTabs.Name = "adminTabs";
            adminTabs.SelectedIndex = 0;
            adminTabs.Size = new Size(1250, 736);
            adminTabs.TabIndex = 0;
            // 
            // secretariesTabPage
            // 
            secretariesTabPage.Controls.Add(secretariesDataGridView);
            secretariesTabPage.Controls.Add(secretaryToolbarPanel);
            secretariesTabPage.Controls.Add(secretaryTabHeadingLabel);
            secretariesTabPage.Location = new Point(4, 29);
            secretariesTabPage.Name = "secretariesTabPage";
            secretariesTabPage.Padding = new Padding(12);
            secretariesTabPage.Size = new Size(1242, 703);
            secretariesTabPage.TabIndex = 0;
            secretariesTabPage.Text = "Secretaries";
            // 
            // secretariesDataGridView
            // 
            secretariesDataGridView.ColumnHeadersHeight = 29;
            secretariesDataGridView.Columns.AddRange(new DataGridViewColumn[] { secretaryNameColumn, secretaryAddressColumn, secretaryUsernameColumn });
            secretariesDataGridView.Dock = DockStyle.Fill;
            secretariesDataGridView.Location = new Point(12, 168);
            secretariesDataGridView.Name = "secretariesDataGridView";
            secretariesDataGridView.RowHeadersWidth = 51;
            secretariesDataGridView.Size = new Size(1218, 523);
            secretariesDataGridView.TabIndex = 0;
            // 
            // secretaryNameColumn
            // 
            secretaryNameColumn.HeaderText = "Name";
            secretaryNameColumn.MinimumWidth = 6;
            secretaryNameColumn.Name = "secretaryNameColumn";
            secretaryNameColumn.Width = 125;
            // 
            // secretaryAddressColumn
            // 
            secretaryAddressColumn.HeaderText = "Address";
            secretaryAddressColumn.MinimumWidth = 6;
            secretaryAddressColumn.Name = "secretaryAddressColumn";
            secretaryAddressColumn.Width = 125;
            // 
            // secretaryUsernameColumn
            // 
            secretaryUsernameColumn.HeaderText = "Username";
            secretaryUsernameColumn.MinimumWidth = 6;
            secretaryUsernameColumn.Name = "secretaryUsernameColumn";
            secretaryUsernameColumn.Width = 125;
            // 
            // secretaryToolbarPanel
            // 
            secretaryToolbarPanel.BackColor = Color.White;
            secretaryToolbarPanel.Controls.Add(secretarySearchLabel);
            secretaryToolbarPanel.Controls.Add(secretarySearchTextBox);
            secretaryToolbarPanel.Controls.Add(secretaryNameLabel);
            secretaryToolbarPanel.Controls.Add(secretaryNameTextBox);
            secretaryToolbarPanel.Controls.Add(secretaryAddressLabel);
            secretaryToolbarPanel.Controls.Add(secretaryAddressTextBox);
            secretaryToolbarPanel.Controls.Add(secretaryUsernameLabel);
            secretaryToolbarPanel.Controls.Add(secretaryUsernameTextBox);
            secretaryToolbarPanel.Controls.Add(secretaryPasswordLabel);
            secretaryToolbarPanel.Controls.Add(secretaryPasswordTextBox);
            secretaryToolbarPanel.Controls.Add(addSecretaryButton);
            secretaryToolbarPanel.Controls.Add(editSecretaryButton);
            secretaryToolbarPanel.Controls.Add(deleteSecretaryButton);
            secretaryToolbarPanel.Dock = DockStyle.Top;
            secretaryToolbarPanel.Location = new Point(12, 56);
            secretaryToolbarPanel.Name = "secretaryToolbarPanel";
            secretaryToolbarPanel.Size = new Size(1218, 112);
            secretaryToolbarPanel.TabIndex = 1;
            // 
            // secretarySearchLabel
            // 
            secretarySearchLabel.Location = new Point(12, 8);
            secretarySearchLabel.Name = "secretarySearchLabel";
            secretarySearchLabel.Size = new Size(155, 20);
            secretarySearchLabel.TabIndex = 0;
            secretarySearchLabel.Text = "Search";
            // 
            // secretarySearchTextBox
            // 
            secretarySearchTextBox.Location = new Point(12, 31);
            secretarySearchTextBox.Name = "secretarySearchTextBox";
            secretarySearchTextBox.PlaceholderText = "Search by name";
            secretarySearchTextBox.Size = new Size(155, 27);
            secretarySearchTextBox.TabIndex = 1;
            // 
            // secretaryNameLabel
            // 
            secretaryNameLabel.Location = new Point(180, 8);
            secretaryNameLabel.Name = "secretaryNameLabel";
            secretaryNameLabel.Size = new Size(155, 20);
            secretaryNameLabel.TabIndex = 2;
            secretaryNameLabel.Text = "Name";
            // 
            // secretaryNameTextBox
            // 
            secretaryNameTextBox.Location = new Point(180, 31);
            secretaryNameTextBox.Name = "secretaryNameTextBox";
            secretaryNameTextBox.Size = new Size(155, 27);
            secretaryNameTextBox.TabIndex = 3;
            // 
            // secretaryAddressLabel
            // 
            secretaryAddressLabel.Location = new Point(348, 8);
            secretaryAddressLabel.Name = "secretaryAddressLabel";
            secretaryAddressLabel.Size = new Size(180, 20);
            secretaryAddressLabel.TabIndex = 4;
            secretaryAddressLabel.Text = "Address";
            // 
            // secretaryAddressTextBox
            // 
            secretaryAddressTextBox.Location = new Point(348, 31);
            secretaryAddressTextBox.Name = "secretaryAddressTextBox";
            secretaryAddressTextBox.Size = new Size(180, 27);
            secretaryAddressTextBox.TabIndex = 5;
            // 
            // secretaryUsernameLabel
            // 
            secretaryUsernameLabel.Location = new Point(541, 8);
            secretaryUsernameLabel.Name = "secretaryUsernameLabel";
            secretaryUsernameLabel.Size = new Size(145, 20);
            secretaryUsernameLabel.TabIndex = 6;
            secretaryUsernameLabel.Text = "Username";
            // 
            // secretaryUsernameTextBox
            // 
            secretaryUsernameTextBox.Location = new Point(541, 31);
            secretaryUsernameTextBox.Name = "secretaryUsernameTextBox";
            secretaryUsernameTextBox.Size = new Size(145, 27);
            secretaryUsernameTextBox.TabIndex = 7;
            // 
            // secretaryPasswordLabel
            // 
            secretaryPasswordLabel.Location = new Point(699, 8);
            secretaryPasswordLabel.Name = "secretaryPasswordLabel";
            secretaryPasswordLabel.Size = new Size(145, 20);
            secretaryPasswordLabel.TabIndex = 8;
            secretaryPasswordLabel.Text = "Password";
            // 
            // secretaryPasswordTextBox
            // 
            secretaryPasswordTextBox.Location = new Point(699, 31);
            secretaryPasswordTextBox.Name = "secretaryPasswordTextBox";
            secretaryPasswordTextBox.Size = new Size(145, 27);
            secretaryPasswordTextBox.TabIndex = 9;
            secretaryPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // addSecretaryButton
            // 
            addSecretaryButton.Location = new Point(12, 68);
            addSecretaryButton.Name = "addSecretaryButton";
            addSecretaryButton.Size = new Size(95, 34);
            addSecretaryButton.TabIndex = 10;
            addSecretaryButton.Text = "Add";
            // 
            // editSecretaryButton
            // 
            editSecretaryButton.Location = new Point(116, 68);
            editSecretaryButton.Name = "editSecretaryButton";
            editSecretaryButton.Size = new Size(95, 34);
            editSecretaryButton.TabIndex = 11;
            editSecretaryButton.Text = "Edit";
            // 
            // deleteSecretaryButton
            // 
            deleteSecretaryButton.Location = new Point(220, 68);
            deleteSecretaryButton.Name = "deleteSecretaryButton";
            deleteSecretaryButton.Size = new Size(95, 34);
            deleteSecretaryButton.TabIndex = 12;
            deleteSecretaryButton.Text = "Delete";
            // 
            // secretaryTabHeadingLabel
            // 
            secretaryTabHeadingLabel.Dock = DockStyle.Top;
            secretaryTabHeadingLabel.Location = new Point(12, 12);
            secretaryTabHeadingLabel.Name = "secretaryTabHeadingLabel";
            secretaryTabHeadingLabel.Size = new Size(1218, 44);
            secretaryTabHeadingLabel.TabIndex = 2;
            secretaryTabHeadingLabel.Text = "Secretary Management";
            // 
            // trainersTabPage
            // 
            trainersTabPage.Controls.Add(trainersDataGridView);
            trainersTabPage.Controls.Add(trainerCoursesPanel);
            trainersTabPage.Controls.Add(trainerToolbarPanel);
            trainersTabPage.Controls.Add(trainerTabHeadingLabel);
            trainersTabPage.Location = new Point(4, 29);
            trainersTabPage.Name = "trainersTabPage";
            trainersTabPage.Padding = new Padding(12);
            trainersTabPage.Size = new Size(1242, 703);
            trainersTabPage.TabIndex = 1;
            trainersTabPage.Text = "Trainers";
            // 
            // trainersDataGridView
            // 
            trainersDataGridView.ColumnHeadersHeight = 29;
            trainersDataGridView.Columns.AddRange(new DataGridViewColumn[] { trainerNameColumn, trainerAddressColumn, trainerSalaryColumn });
            trainersDataGridView.Dock = DockStyle.Fill;
            trainersDataGridView.Location = new Point(12, 168);
            trainersDataGridView.Name = "trainersDataGridView";
            trainersDataGridView.RowHeadersWidth = 51;
            trainersDataGridView.Size = new Size(1218, 333);
            trainersDataGridView.TabIndex = 0;
            // 
            // trainerNameColumn
            // 
            trainerNameColumn.HeaderText = "Name";
            trainerNameColumn.MinimumWidth = 6;
            trainerNameColumn.Name = "trainerNameColumn";
            trainerNameColumn.Width = 125;
            // 
            // trainerAddressColumn
            // 
            trainerAddressColumn.HeaderText = "Address";
            trainerAddressColumn.MinimumWidth = 6;
            trainerAddressColumn.Name = "trainerAddressColumn";
            trainerAddressColumn.Width = 125;
            // 
            // trainerSalaryColumn
            // 
            trainerSalaryColumn.HeaderText = "Salary";
            trainerSalaryColumn.MinimumWidth = 6;
            trainerSalaryColumn.Name = "trainerSalaryColumn";
            trainerSalaryColumn.Width = 125;
            // 
            // trainerCoursesPanel
            // 
            trainerCoursesPanel.BackColor = Color.White;
            trainerCoursesPanel.Controls.Add(trainerCoursesDataGridView);
            trainerCoursesPanel.Controls.Add(trainerCoursesHeadingLabel);
            trainerCoursesPanel.Dock = DockStyle.Bottom;
            trainerCoursesPanel.Location = new Point(12, 501);
            trainerCoursesPanel.Name = "trainerCoursesPanel";
            trainerCoursesPanel.Size = new Size(1218, 190);
            trainerCoursesPanel.TabIndex = 1;
            // 
            // trainerCoursesDataGridView
            // 
            trainerCoursesDataGridView.ColumnHeadersHeight = 29;
            trainerCoursesDataGridView.Columns.AddRange(new DataGridViewColumn[] { trainerCourseNameColumn, trainerCourseDescriptionColumn });
            trainerCoursesDataGridView.Dock = DockStyle.Fill;
            trainerCoursesDataGridView.Location = new Point(0, 34);
            trainerCoursesDataGridView.Name = "trainerCoursesDataGridView";
            trainerCoursesDataGridView.RowHeadersWidth = 51;
            trainerCoursesDataGridView.Size = new Size(1218, 156);
            trainerCoursesDataGridView.TabIndex = 0;
            // 
            // trainerCourseNameColumn
            // 
            trainerCourseNameColumn.HeaderText = "Course";
            trainerCourseNameColumn.MinimumWidth = 6;
            trainerCourseNameColumn.Name = "trainerCourseNameColumn";
            trainerCourseNameColumn.Width = 125;
            // 
            // trainerCourseDescriptionColumn
            // 
            trainerCourseDescriptionColumn.HeaderText = "Description";
            trainerCourseDescriptionColumn.MinimumWidth = 6;
            trainerCourseDescriptionColumn.Name = "trainerCourseDescriptionColumn";
            trainerCourseDescriptionColumn.Width = 125;
            // 
            // trainerCoursesHeadingLabel
            // 
            trainerCoursesHeadingLabel.Dock = DockStyle.Top;
            trainerCoursesHeadingLabel.Location = new Point(0, 0);
            trainerCoursesHeadingLabel.Name = "trainerCoursesHeadingLabel";
            trainerCoursesHeadingLabel.Padding = new Padding(8, 0, 0, 0);
            trainerCoursesHeadingLabel.Size = new Size(1218, 34);
            trainerCoursesHeadingLabel.TabIndex = 1;
            trainerCoursesHeadingLabel.Text = "Courses taught by selected trainer";
            // 
            // trainerToolbarPanel
            // 
            trainerToolbarPanel.BackColor = Color.White;
            trainerToolbarPanel.Controls.Add(trainerSearchLabel);
            trainerToolbarPanel.Controls.Add(trainerSearchTextBox);
            trainerToolbarPanel.Controls.Add(trainerNameLabel);
            trainerToolbarPanel.Controls.Add(trainerNameTextBox);
            trainerToolbarPanel.Controls.Add(trainerAddressLabel);
            trainerToolbarPanel.Controls.Add(trainerAddressTextBox);
            trainerToolbarPanel.Controls.Add(trainerSalaryLabel);
            trainerToolbarPanel.Controls.Add(trainerSalaryTextBox);
            trainerToolbarPanel.Controls.Add(addTrainerButton);
            trainerToolbarPanel.Controls.Add(editTrainerButton);
            trainerToolbarPanel.Controls.Add(deleteTrainerButton);
            trainerToolbarPanel.Dock = DockStyle.Top;
            trainerToolbarPanel.Location = new Point(12, 56);
            trainerToolbarPanel.Name = "trainerToolbarPanel";
            trainerToolbarPanel.Size = new Size(1218, 112);
            trainerToolbarPanel.TabIndex = 2;
            // 
            // trainerSearchLabel
            // 
            trainerSearchLabel.Location = new Point(12, 8);
            trainerSearchLabel.Name = "trainerSearchLabel";
            trainerSearchLabel.Size = new Size(135, 20);
            trainerSearchLabel.TabIndex = 0;
            trainerSearchLabel.Text = "Search";
            // 
            // trainerSearchTextBox
            // 
            trainerSearchTextBox.Location = new Point(12, 31);
            trainerSearchTextBox.Name = "trainerSearchTextBox";
            trainerSearchTextBox.PlaceholderText = "Search by name";
            trainerSearchTextBox.Size = new Size(135, 27);
            trainerSearchTextBox.TabIndex = 1;
            // 
            // trainerNameLabel
            // 
            trainerNameLabel.Location = new Point(160, 8);
            trainerNameLabel.Name = "trainerNameLabel";
            trainerNameLabel.Size = new Size(135, 20);
            trainerNameLabel.TabIndex = 2;
            trainerNameLabel.Text = "Name";
            // 
            // trainerNameTextBox
            // 
            trainerNameTextBox.Location = new Point(160, 31);
            trainerNameTextBox.Name = "trainerNameTextBox";
            trainerNameTextBox.Size = new Size(135, 27);
            trainerNameTextBox.TabIndex = 3;
            // 
            // trainerAddressLabel
            // 
            trainerAddressLabel.Location = new Point(308, 8);
            trainerAddressLabel.Name = "trainerAddressLabel";
            trainerAddressLabel.Size = new Size(160, 20);
            trainerAddressLabel.TabIndex = 4;
            trainerAddressLabel.Text = "Address";
            // 
            // trainerAddressTextBox
            // 
            trainerAddressTextBox.Location = new Point(308, 31);
            trainerAddressTextBox.Name = "trainerAddressTextBox";
            trainerAddressTextBox.Size = new Size(160, 27);
            trainerAddressTextBox.TabIndex = 5;
            // 
            // trainerSalaryLabel
            // 
            trainerSalaryLabel.Location = new Point(481, 8);
            trainerSalaryLabel.Name = "trainerSalaryLabel";
            trainerSalaryLabel.Size = new Size(120, 20);
            trainerSalaryLabel.TabIndex = 6;
            trainerSalaryLabel.Text = "Salary";
            // 
            // trainerSalaryTextBox
            // 
            trainerSalaryTextBox.Location = new Point(481, 31);
            trainerSalaryTextBox.Name = "trainerSalaryTextBox";
            trainerSalaryTextBox.Size = new Size(120, 27);
            trainerSalaryTextBox.TabIndex = 7;
            // 
            // addTrainerButton
            // 
            addTrainerButton.Location = new Point(12, 68);
            addTrainerButton.Name = "addTrainerButton";
            addTrainerButton.Size = new Size(90, 34);
            addTrainerButton.TabIndex = 10;
            addTrainerButton.Text = "Add";
            // 
            // editTrainerButton
            // 
            editTrainerButton.Location = new Point(111, 68);
            editTrainerButton.Name = "editTrainerButton";
            editTrainerButton.Size = new Size(90, 34);
            editTrainerButton.TabIndex = 11;
            editTrainerButton.Text = "Edit";
            // 
            // deleteTrainerButton
            // 
            deleteTrainerButton.Location = new Point(210, 68);
            deleteTrainerButton.Name = "deleteTrainerButton";
            deleteTrainerButton.Size = new Size(90, 34);
            deleteTrainerButton.TabIndex = 12;
            deleteTrainerButton.Text = "Delete";
            // 
            // trainerTabHeadingLabel
            // 
            trainerTabHeadingLabel.Dock = DockStyle.Top;
            trainerTabHeadingLabel.Location = new Point(12, 12);
            trainerTabHeadingLabel.Name = "trainerTabHeadingLabel";
            trainerTabHeadingLabel.Size = new Size(1218, 44);
            trainerTabHeadingLabel.TabIndex = 3;
            trainerTabHeadingLabel.Text = "Trainer Management";
            // 
            // coursesTabPage
            // 
            coursesTabPage.Controls.Add(coursesDataGridView);
            coursesTabPage.Controls.Add(courseToolbarPanel);
            coursesTabPage.Controls.Add(courseTabHeadingLabel);
            coursesTabPage.Location = new Point(4, 29);
            coursesTabPage.Name = "coursesTabPage";
            coursesTabPage.Padding = new Padding(12);
            coursesTabPage.Size = new Size(1242, 703);
            coursesTabPage.TabIndex = 2;
            coursesTabPage.Text = "Courses";
            // 
            // coursesDataGridView
            // 
            coursesDataGridView.ColumnHeadersHeight = 29;
            coursesDataGridView.Columns.AddRange(new DataGridViewColumn[] { courseNameColumn, courseDescriptionColumn, courseFeeColumn, courseTrainerColumn });
            coursesDataGridView.Dock = DockStyle.Fill;
            coursesDataGridView.Location = new Point(12, 168);
            coursesDataGridView.Name = "coursesDataGridView";
            coursesDataGridView.RowHeadersWidth = 51;
            coursesDataGridView.Size = new Size(1218, 523);
            coursesDataGridView.TabIndex = 0;
            // 
            // courseNameColumn
            // 
            courseNameColumn.HeaderText = "Title";
            courseNameColumn.MinimumWidth = 6;
            courseNameColumn.Name = "courseNameColumn";
            courseNameColumn.Width = 125;
            // 
            // courseDescriptionColumn
            // 
            courseDescriptionColumn.HeaderText = "Description";
            courseDescriptionColumn.MinimumWidth = 6;
            courseDescriptionColumn.Name = "courseDescriptionColumn";
            courseDescriptionColumn.Width = 125;
            // 
            // courseFeeColumn
            // 
            courseFeeColumn.HeaderText = "Fee";
            courseFeeColumn.MinimumWidth = 6;
            courseFeeColumn.Name = "courseFeeColumn";
            courseFeeColumn.Width = 125;
            // 
            // courseTrainerColumn
            // 
            courseTrainerColumn.HeaderText = "Trainer";
            courseTrainerColumn.MinimumWidth = 6;
            courseTrainerColumn.Name = "courseTrainerColumn";
            courseTrainerColumn.Width = 125;
            // 
            // courseToolbarPanel
            // 
            courseToolbarPanel.BackColor = Color.White;
            courseToolbarPanel.Controls.Add(courseSearchLabel);
            courseToolbarPanel.Controls.Add(courseSearchTextBox);
            courseToolbarPanel.Controls.Add(courseTitleLabel);
            courseToolbarPanel.Controls.Add(courseTitleTextBox);
            courseToolbarPanel.Controls.Add(courseDescriptionLabel);
            courseToolbarPanel.Controls.Add(courseDescriptionTextBox);
            courseToolbarPanel.Controls.Add(courseFeeLabel);
            courseToolbarPanel.Controls.Add(courseFeeTextBox);
            courseToolbarPanel.Controls.Add(assignedTrainerLabel);
            courseToolbarPanel.Controls.Add(assignedTrainerComboBox);
            courseToolbarPanel.Controls.Add(addCourseButton);
            courseToolbarPanel.Controls.Add(editCourseButton);
            courseToolbarPanel.Controls.Add(deleteCourseButton);
            courseToolbarPanel.Dock = DockStyle.Top;
            courseToolbarPanel.Location = new Point(12, 56);
            courseToolbarPanel.Name = "courseToolbarPanel";
            courseToolbarPanel.Size = new Size(1218, 112);
            courseToolbarPanel.TabIndex = 1;
            // 
            // courseSearchLabel
            // 
            courseSearchLabel.Location = new Point(12, 8);
            courseSearchLabel.Name = "courseSearchLabel";
            courseSearchLabel.Size = new Size(145, 20);
            courseSearchLabel.TabIndex = 0;
            courseSearchLabel.Text = "Search";
            // 
            // courseSearchTextBox
            // 
            courseSearchTextBox.Location = new Point(12, 31);
            courseSearchTextBox.Name = "courseSearchTextBox";
            courseSearchTextBox.PlaceholderText = "Search course title";
            courseSearchTextBox.Size = new Size(145, 27);
            courseSearchTextBox.TabIndex = 1;
            // 
            // courseTitleLabel
            // 
            courseTitleLabel.Location = new Point(170, 8);
            courseTitleLabel.Name = "courseTitleLabel";
            courseTitleLabel.Size = new Size(145, 20);
            courseTitleLabel.TabIndex = 2;
            courseTitleLabel.Text = "Title";
            // 
            // courseTitleTextBox
            // 
            courseTitleTextBox.Location = new Point(170, 31);
            courseTitleTextBox.Name = "courseTitleTextBox";
            courseTitleTextBox.Size = new Size(145, 27);
            courseTitleTextBox.TabIndex = 3;
            // 
            // courseDescriptionLabel
            // 
            courseDescriptionLabel.Location = new Point(328, 8);
            courseDescriptionLabel.Name = "courseDescriptionLabel";
            courseDescriptionLabel.Size = new Size(190, 20);
            courseDescriptionLabel.TabIndex = 4;
            courseDescriptionLabel.Text = "Description";
            // 
            // courseDescriptionTextBox
            // 
            courseDescriptionTextBox.Location = new Point(328, 31);
            courseDescriptionTextBox.Name = "courseDescriptionTextBox";
            courseDescriptionTextBox.Size = new Size(190, 27);
            courseDescriptionTextBox.TabIndex = 5;
            // 
            // courseFeeLabel
            // 
            courseFeeLabel.Location = new Point(531, 8);
            courseFeeLabel.Name = "courseFeeLabel";
            courseFeeLabel.Size = new Size(110, 20);
            courseFeeLabel.TabIndex = 6;
            courseFeeLabel.Text = "Fee";
            // 
            // courseFeeTextBox
            // 
            courseFeeTextBox.Location = new Point(531, 31);
            courseFeeTextBox.Name = "courseFeeTextBox";
            courseFeeTextBox.Size = new Size(110, 27);
            courseFeeTextBox.TabIndex = 7;
            // 
            // assignedTrainerLabel
            // 
            assignedTrainerLabel.Location = new Point(654, 8);
            assignedTrainerLabel.Name = "assignedTrainerLabel";
            assignedTrainerLabel.Size = new Size(170, 20);
            assignedTrainerLabel.TabIndex = 8;
            assignedTrainerLabel.Text = "Assigned Trainer";
            // 
            // assignedTrainerComboBox
            // 
            assignedTrainerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            assignedTrainerComboBox.Location = new Point(654, 31);
            assignedTrainerComboBox.Name = "assignedTrainerComboBox";
            assignedTrainerComboBox.Size = new Size(170, 28);
            assignedTrainerComboBox.TabIndex = 9;
            // 
            // addCourseButton
            // 
            addCourseButton.Location = new Point(12, 68);
            addCourseButton.Name = "addCourseButton";
            addCourseButton.Size = new Size(90, 34);
            addCourseButton.TabIndex = 10;
            addCourseButton.Text = "Add";
            // 
            // editCourseButton
            // 
            editCourseButton.Location = new Point(111, 68);
            editCourseButton.Name = "editCourseButton";
            editCourseButton.Size = new Size(90, 34);
            editCourseButton.TabIndex = 11;
            editCourseButton.Text = "Edit";
            // 
            // deleteCourseButton
            // 
            deleteCourseButton.Location = new Point(210, 68);
            deleteCourseButton.Name = "deleteCourseButton";
            deleteCourseButton.Size = new Size(90, 34);
            deleteCourseButton.TabIndex = 12;
            deleteCourseButton.Text = "Delete";
            // 
            // courseTabHeadingLabel
            // 
            courseTabHeadingLabel.Dock = DockStyle.Top;
            courseTabHeadingLabel.Location = new Point(12, 12);
            courseTabHeadingLabel.Name = "courseTabHeadingLabel";
            courseTabHeadingLabel.Size = new Size(1218, 44);
            courseTabHeadingLabel.TabIndex = 2;
            courseTabHeadingLabel.Text = "Course Management";
            // 
            // reportsTabPage
            // 
            reportsTabPage.Controls.Add(reportsSplitContainer);
            reportsTabPage.Controls.Add(highestRegistrationsSummaryLabel);
            reportsTabPage.Controls.Add(reportTotalsSummaryLabel);
            reportsTabPage.Controls.Add(reportsTabHeadingLabel);
            reportsTabPage.Location = new Point(4, 29);
            reportsTabPage.Name = "reportsTabPage";
            reportsTabPage.Padding = new Padding(12);
            reportsTabPage.Size = new Size(1242, 703);
            reportsTabPage.TabIndex = 3;
            reportsTabPage.Text = "Reports";
            // 
            // reportsSplitContainer
            // 
            reportsSplitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportsSplitContainer.Location = new Point(12, 136);
            reportsSplitContainer.Name = "reportsSplitContainer";
            // 
            // reportsSplitContainer.Panel1
            // 
            reportsSplitContainer.Panel1.Controls.Add(traineesPerCourseDataGridView);
            reportsSplitContainer.Panel1.Controls.Add(registrationsReportHeadingLabel);
            reportsSplitContainer.Panel1MinSize = 250;
            // 
            // reportsSplitContainer.Panel2
            // 
            reportsSplitContainer.Panel2.Controls.Add(paymentsPerCourseDataGridView);
            reportsSplitContainer.Panel2.Controls.Add(paymentsReportHeadingLabel);
            reportsSplitContainer.Panel2MinSize = 250;
            reportsSplitContainer.Size = new Size(1218, 507);
            reportsSplitContainer.SplitterDistance = 609;
            reportsSplitContainer.TabIndex = 0;
            // 
            // traineesPerCourseDataGridView
            // 
            traineesPerCourseDataGridView.ColumnHeadersHeight = 29;
            traineesPerCourseDataGridView.Columns.AddRange(new DataGridViewColumn[] { reportRegistrationCourseColumn, reportTraineeCountColumn });
            traineesPerCourseDataGridView.Dock = DockStyle.Fill;
            traineesPerCourseDataGridView.Location = new Point(0, 40);
            traineesPerCourseDataGridView.Name = "traineesPerCourseDataGridView";
            traineesPerCourseDataGridView.RowHeadersWidth = 51;
            traineesPerCourseDataGridView.Size = new Size(609, 547);
            traineesPerCourseDataGridView.TabIndex = 0;
            // 
            // reportRegistrationCourseColumn
            // 
            reportRegistrationCourseColumn.HeaderText = "Course";
            reportRegistrationCourseColumn.MinimumWidth = 6;
            reportRegistrationCourseColumn.Name = "reportRegistrationCourseColumn";
            reportRegistrationCourseColumn.Width = 125;
            // 
            // reportTraineeCountColumn
            // 
            reportTraineeCountColumn.HeaderText = "Registered Trainees";
            reportTraineeCountColumn.MinimumWidth = 6;
            reportTraineeCountColumn.Name = "reportTraineeCountColumn";
            reportTraineeCountColumn.Width = 125;
            // 
            // registrationsReportHeadingLabel
            // 
            registrationsReportHeadingLabel.Dock = DockStyle.Top;
            registrationsReportHeadingLabel.Location = new Point(0, 0);
            registrationsReportHeadingLabel.Name = "registrationsReportHeadingLabel";
            registrationsReportHeadingLabel.Padding = new Padding(10, 0, 0, 0);
            registrationsReportHeadingLabel.Size = new Size(609, 40);
            registrationsReportHeadingLabel.TabIndex = 1;
            registrationsReportHeadingLabel.Text = "Registered trainees per course";
            // 
            // paymentsPerCourseDataGridView
            // 
            paymentsPerCourseDataGridView.ColumnHeadersHeight = 29;
            paymentsPerCourseDataGridView.Columns.AddRange(new DataGridViewColumn[] { reportPaymentCourseColumn, reportPaymentTotalColumn });
            paymentsPerCourseDataGridView.Dock = DockStyle.Fill;
            paymentsPerCourseDataGridView.Location = new Point(0, 40);
            paymentsPerCourseDataGridView.Name = "paymentsPerCourseDataGridView";
            paymentsPerCourseDataGridView.RowHeadersWidth = 51;
            paymentsPerCourseDataGridView.Size = new Size(605, 547);
            paymentsPerCourseDataGridView.TabIndex = 0;
            // 
            // reportPaymentCourseColumn
            // 
            reportPaymentCourseColumn.HeaderText = "Course";
            reportPaymentCourseColumn.MinimumWidth = 6;
            reportPaymentCourseColumn.Name = "reportPaymentCourseColumn";
            reportPaymentCourseColumn.Width = 125;
            // 
            // reportPaymentTotalColumn
            // 
            reportPaymentTotalColumn.HeaderText = "Total Payments";
            reportPaymentTotalColumn.MinimumWidth = 6;
            reportPaymentTotalColumn.Name = "reportPaymentTotalColumn";
            reportPaymentTotalColumn.Width = 125;
            // 
            // paymentsReportHeadingLabel
            // 
            paymentsReportHeadingLabel.Dock = DockStyle.Top;
            paymentsReportHeadingLabel.Location = new Point(0, 0);
            paymentsReportHeadingLabel.Name = "paymentsReportHeadingLabel";
            paymentsReportHeadingLabel.Padding = new Padding(10, 0, 0, 0);
            paymentsReportHeadingLabel.Size = new Size(605, 40);
            paymentsReportHeadingLabel.TabIndex = 1;
            paymentsReportHeadingLabel.Text = "Total payments received per course";
            // 
            // reportTotalsSummaryLabel
            // 
            reportTotalsSummaryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            reportTotalsSummaryLabel.BackColor = Color.White;
            reportTotalsSummaryLabel.Location = new Point(12, 56);
            reportTotalsSummaryLabel.Name = "reportTotalsSummaryLabel";
            reportTotalsSummaryLabel.Padding = new Padding(12, 4, 12, 4);
            reportTotalsSummaryLabel.Size = new Size(1218, 72);
            reportTotalsSummaryLabel.TabIndex = 2;
            reportTotalsSummaryLabel.Text = "Report totals are unavailable.";
            reportTotalsSummaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // highestRegistrationsSummaryLabel
            // 
            highestRegistrationsSummaryLabel.BackColor = Color.White;
            highestRegistrationsSummaryLabel.Dock = DockStyle.Bottom;
            highestRegistrationsSummaryLabel.Location = new Point(12, 643);
            highestRegistrationsSummaryLabel.Name = "highestRegistrationsSummaryLabel";
            highestRegistrationsSummaryLabel.Padding = new Padding(10, 0, 0, 0);
            highestRegistrationsSummaryLabel.Size = new Size(1218, 48);
            highestRegistrationsSummaryLabel.TabIndex = 1;
            highestRegistrationsSummaryLabel.Text = "Course with the highest number of registered trainees: —";
            highestRegistrationsSummaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // reportsTabHeadingLabel
            // 
            reportsTabHeadingLabel.Dock = DockStyle.Top;
            reportsTabHeadingLabel.Location = new Point(12, 12);
            reportsTabHeadingLabel.Name = "reportsTabHeadingLabel";
            reportsTabHeadingLabel.Size = new Size(1218, 44);
            reportsTabHeadingLabel.TabIndex = 2;
            reportsTabHeadingLabel.Text = "Course Reports";
            // 
            // AdminDashboard
            // 
            ClientSize = new Size(1250, 800);
            Controls.Add(adminTabs);
            Controls.Add(dashboardHeaderPanel);
            MinimumSize = new Size(1000, 700);
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            dashboardHeaderPanel.ResumeLayout(false);
            adminTabs.ResumeLayout(false);
            secretariesTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)secretariesDataGridView).EndInit();
            secretaryToolbarPanel.ResumeLayout(false);
            secretaryToolbarPanel.PerformLayout();
            trainersTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trainersDataGridView).EndInit();
            trainerCoursesPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trainerCoursesDataGridView).EndInit();
            trainerToolbarPanel.ResumeLayout(false);
            trainerToolbarPanel.PerformLayout();
            coursesTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)coursesDataGridView).EndInit();
            courseToolbarPanel.ResumeLayout(false);
            courseToolbarPanel.PerformLayout();
            reportsTabPage.ResumeLayout(false);
            reportsSplitContainer.Panel1.ResumeLayout(false);
            reportsSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportsSplitContainer).EndInit();
            reportsSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)traineesPerCourseDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)paymentsPerCourseDataGridView).EndInit();
            ResumeLayout(false);
        }
    }
}
