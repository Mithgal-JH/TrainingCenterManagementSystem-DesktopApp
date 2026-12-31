using System.Drawing;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class SecretaryDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel dashboardHeaderPanel;
        private Label dashboardTitleLabel;
        private Button logoutButton;
        private TabControl secretaryTabs;
        private TabPage traineesTabPage;
        private TabPage trainingGroupsTabPage;
        private TabPage courseRegistrationTabPage;
        private TabPage groupAllocationTabPage;
        private TabPage paymentsTabPage;
        private Label traineeTabHeadingLabel;
        private Panel traineeToolbarPanel;
        private Label traineeSearchLabel;
        private TextBox traineeSearchTextBox;
        private Label traineeNameLabel;
        private TextBox traineeNameTextBox;
        private Label traineeAddressLabel;
        private TextBox traineeAddressTextBox;
        private Label traineePhoneLabel;
        private TextBox traineePhoneTextBox;
        private Button addTraineeButton;
        private Button editTraineeButton;
        private Button deleteTraineeButton;
        private DataGridView traineesDataGridView;
        private DataGridViewTextBoxColumn traineeNameColumn;
        private DataGridViewTextBoxColumn traineeAddressColumn;
        private DataGridViewTextBoxColumn traineePhoneColumn;
        private Panel traineeCoursesPanel;
        private Label traineeCoursesHeadingLabel;
        private DataGridView traineeCoursesDataGridView;
        private DataGridViewTextBoxColumn traineeCourseNameColumn;
        private DataGridViewTextBoxColumn traineeRegistrationDateColumn;
        private Label traineeTrainingGroupsHeadingLabel;
        private DataGridView traineeTrainingGroupsDataGridView;
        private DataGridViewTextBoxColumn traineeTrainingGroupCourseColumn;
        private DataGridViewTextBoxColumn traineeTrainingGroupTimeColumn;
        private DataGridViewTextBoxColumn traineeTrainingGroupRoomColumn;
        private Label trainingGroupTabHeadingLabel;
        private Panel trainingGroupToolbarPanel;
        private Label groupCourseLabel;
        private ComboBox groupCourseComboBox;
        private Label trainingTimeLabel;
        private TextBox trainingTimeTextBox;
        private Label trainingRoomLabel;
        private TextBox trainingRoomTextBox;
        private Button addTrainingGroupButton;
        private Button editTrainingGroupButton;
        private Button deleteTrainingGroupButton;
        private DataGridView trainingGroupsDataGridView;
        private DataGridViewTextBoxColumn groupCourseColumn;
        private DataGridViewTextBoxColumn groupTimeColumn;
        private DataGridViewTextBoxColumn groupRoomColumn;
        private Label registrationTabHeadingLabel;
        private Panel registrationToolbarPanel;
        private Label registrationTraineeLabel;
        private ComboBox registrationTraineeComboBox;
        private Label registrationCourseLabel;
        private ComboBox registrationCourseComboBox;
        private Label registrationDateLabel;
        private DateTimePicker registrationDatePicker;
        private Button registerTraineeButton;
        private DataGridView courseRegistrationsDataGridView;
        private DataGridViewTextBoxColumn registrationGridTraineeColumn;
        private DataGridViewTextBoxColumn registrationGridCourseColumn;
        private DataGridViewTextBoxColumn registrationGridDateColumn;
        private Label allocationTabHeadingLabel;
        private Panel allocationToolbarPanel;
        private Label allocationCourseLabel;
        private ComboBox allocationCourseComboBox;
        private Label allocationGroupLabel;
        private ComboBox allocationGroupComboBox;
        private Button assignTraineeButton;
        private Button removeTraineeButton;
        private SplitContainer allocationSplitContainer;
        private Label unassignedTraineesHeadingLabel;
        private DataGridView unassignedTraineesDataGridView;
        private DataGridViewTextBoxColumn unassignedTraineeNameColumn;
        private DataGridViewTextBoxColumn unassignedTraineeCourseColumn;
        private Label assignedTraineesHeadingLabel;
        private DataGridView assignedTraineesDataGridView;
        private DataGridViewTextBoxColumn assignedTraineeNameColumn;
        private DataGridViewTextBoxColumn assignedTraineeGroupColumn;
        private Label paymentTabHeadingLabel;
        private Panel paymentToolbarPanel;
        private Label paymentTraineeLabel;
        private ComboBox paymentTraineeComboBox;
        private Label paymentRegistrationLabel;
        private ComboBox paymentRegistrationComboBox;
        private Label paymentDateLabel;
        private DateTimePicker paymentDatePicker;
        private Label paymentAmountLabel;
        private TextBox paymentAmountTextBox;
        private Label courseFeeCaptionLabel;
        private Label courseFeeLabel;
        private Label totalPaidCaptionLabel;
        private Label totalPaidLabel;
        private Label remainingBalanceCaptionLabel;
        private Label remainingBalanceLabel;
        private Button recordPaymentButton;
        private DataGridView paymentHistoryDataGridView;
        private DataGridViewTextBoxColumn paymentDateColumn;
        private DataGridViewTextBoxColumn paymentAmountColumn;
        private DataGridViewTextBoxColumn paymentCourseColumn;
        private DataGridViewTextBoxColumn paymentTraineeColumn;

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
            secretaryTabs = new TabControl();
            traineesTabPage = new TabPage();
            traineesDataGridView = new DataGridView();
            traineeNameColumn = new DataGridViewTextBoxColumn();
            traineeAddressColumn = new DataGridViewTextBoxColumn();
            traineePhoneColumn = new DataGridViewTextBoxColumn();
            traineeCoursesPanel = new Panel();
            traineeCoursesDataGridView = new DataGridView();
            traineeCourseNameColumn = new DataGridViewTextBoxColumn();
            traineeRegistrationDateColumn = new DataGridViewTextBoxColumn();
            traineeCoursesHeadingLabel = new Label();
            traineeTrainingGroupsHeadingLabel = new Label();
            traineeTrainingGroupsDataGridView = new DataGridView();
            traineeTrainingGroupCourseColumn = new DataGridViewTextBoxColumn();
            traineeTrainingGroupTimeColumn = new DataGridViewTextBoxColumn();
            traineeTrainingGroupRoomColumn = new DataGridViewTextBoxColumn();
            traineeToolbarPanel = new Panel();
            traineeSearchLabel = new Label();
            traineeSearchTextBox = new TextBox();
            traineeNameLabel = new Label();
            traineeNameTextBox = new TextBox();
            traineeAddressLabel = new Label();
            traineeAddressTextBox = new TextBox();
            traineePhoneLabel = new Label();
            traineePhoneTextBox = new TextBox();
            addTraineeButton = new Button();
            editTraineeButton = new Button();
            deleteTraineeButton = new Button();
            traineeTabHeadingLabel = new Label();
            trainingGroupsTabPage = new TabPage();
            trainingGroupsDataGridView = new DataGridView();
            groupCourseColumn = new DataGridViewTextBoxColumn();
            groupTimeColumn = new DataGridViewTextBoxColumn();
            groupRoomColumn = new DataGridViewTextBoxColumn();
            trainingGroupToolbarPanel = new Panel();
            groupCourseLabel = new Label();
            groupCourseComboBox = new ComboBox();
            trainingTimeLabel = new Label();
            trainingTimeTextBox = new TextBox();
            trainingRoomLabel = new Label();
            trainingRoomTextBox = new TextBox();
            addTrainingGroupButton = new Button();
            editTrainingGroupButton = new Button();
            deleteTrainingGroupButton = new Button();
            trainingGroupTabHeadingLabel = new Label();
            courseRegistrationTabPage = new TabPage();
            courseRegistrationsDataGridView = new DataGridView();
            registrationGridTraineeColumn = new DataGridViewTextBoxColumn();
            registrationGridCourseColumn = new DataGridViewTextBoxColumn();
            registrationGridDateColumn = new DataGridViewTextBoxColumn();
            registrationToolbarPanel = new Panel();
            registrationTraineeLabel = new Label();
            registrationTraineeComboBox = new ComboBox();
            registrationCourseLabel = new Label();
            registrationCourseComboBox = new ComboBox();
            registrationDateLabel = new Label();
            registrationDatePicker = new DateTimePicker();
            registerTraineeButton = new Button();
            registrationTabHeadingLabel = new Label();
            groupAllocationTabPage = new TabPage();
            allocationSplitContainer = new SplitContainer();
            unassignedTraineesDataGridView = new DataGridView();
            unassignedTraineeNameColumn = new DataGridViewTextBoxColumn();
            unassignedTraineeCourseColumn = new DataGridViewTextBoxColumn();
            unassignedTraineesHeadingLabel = new Label();
            assignedTraineesDataGridView = new DataGridView();
            assignedTraineeNameColumn = new DataGridViewTextBoxColumn();
            assignedTraineeGroupColumn = new DataGridViewTextBoxColumn();
            assignedTraineesHeadingLabel = new Label();
            allocationToolbarPanel = new Panel();
            allocationCourseLabel = new Label();
            allocationCourseComboBox = new ComboBox();
            allocationGroupLabel = new Label();
            allocationGroupComboBox = new ComboBox();
            assignTraineeButton = new Button();
            removeTraineeButton = new Button();
            allocationTabHeadingLabel = new Label();
            paymentsTabPage = new TabPage();
            paymentHistoryDataGridView = new DataGridView();
            paymentDateColumn = new DataGridViewTextBoxColumn();
            paymentAmountColumn = new DataGridViewTextBoxColumn();
            paymentCourseColumn = new DataGridViewTextBoxColumn();
            paymentTraineeColumn = new DataGridViewTextBoxColumn();
            paymentToolbarPanel = new Panel();
            paymentTraineeLabel = new Label();
            paymentTraineeComboBox = new ComboBox();
            paymentRegistrationLabel = new Label();
            paymentRegistrationComboBox = new ComboBox();
            paymentDateLabel = new Label();
            paymentDatePicker = new DateTimePicker();
            paymentAmountLabel = new Label();
            paymentAmountTextBox = new TextBox();
            courseFeeCaptionLabel = new Label();
            courseFeeLabel = new Label();
            totalPaidCaptionLabel = new Label();
            totalPaidLabel = new Label();
            remainingBalanceCaptionLabel = new Label();
            remainingBalanceLabel = new Label();
            recordPaymentButton = new Button();
            paymentTabHeadingLabel = new Label();
            dashboardHeaderPanel.SuspendLayout();
            secretaryTabs.SuspendLayout();
            traineesTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)traineesDataGridView).BeginInit();
            traineeCoursesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)traineeCoursesDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)traineeTrainingGroupsDataGridView).BeginInit();
            traineeToolbarPanel.SuspendLayout();
            trainingGroupsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trainingGroupsDataGridView).BeginInit();
            trainingGroupToolbarPanel.SuspendLayout();
            courseRegistrationTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)courseRegistrationsDataGridView).BeginInit();
            registrationToolbarPanel.SuspendLayout();
            groupAllocationTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)allocationSplitContainer).BeginInit();
            allocationSplitContainer.Panel1.SuspendLayout();
            allocationSplitContainer.Panel2.SuspendLayout();
            allocationSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)unassignedTraineesDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)assignedTraineesDataGridView).BeginInit();
            allocationToolbarPanel.SuspendLayout();
            paymentsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)paymentHistoryDataGridView).BeginInit();
            paymentToolbarPanel.SuspendLayout();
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
            dashboardTitleLabel.Text = "Secretary Dashboard";
            dashboardTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // secretaryTabs
            // 
            secretaryTabs.Controls.Add(traineesTabPage);
            secretaryTabs.Controls.Add(trainingGroupsTabPage);
            secretaryTabs.Controls.Add(courseRegistrationTabPage);
            secretaryTabs.Controls.Add(groupAllocationTabPage);
            secretaryTabs.Controls.Add(paymentsTabPage);
            secretaryTabs.Dock = DockStyle.Fill;
            secretaryTabs.Location = new Point(0, 64);
            secretaryTabs.Name = "secretaryTabs";
            secretaryTabs.SelectedIndex = 0;
            secretaryTabs.Size = new Size(1250, 736);
            secretaryTabs.TabIndex = 0;
            // 
            // traineesTabPage
            // 
            traineesTabPage.Controls.Add(traineesDataGridView);
            traineesTabPage.Controls.Add(traineeCoursesPanel);
            traineesTabPage.Controls.Add(traineeToolbarPanel);
            traineesTabPage.Controls.Add(traineeTabHeadingLabel);
            traineesTabPage.Location = new Point(4, 29);
            traineesTabPage.Name = "traineesTabPage";
            traineesTabPage.Padding = new Padding(12);
            traineesTabPage.Size = new Size(1242, 703);
            traineesTabPage.TabIndex = 0;
            traineesTabPage.Text = "Trainees";
            // 
            // traineesDataGridView
            // 
            traineesDataGridView.ColumnHeadersHeight = 29;
            traineesDataGridView.Columns.AddRange(new DataGridViewColumn[] { traineeNameColumn, traineeAddressColumn, traineePhoneColumn });
            traineesDataGridView.Dock = DockStyle.Fill;
            traineesDataGridView.Location = new Point(12, 168);
            traineesDataGridView.Name = "traineesDataGridView";
            traineesDataGridView.RowHeadersWidth = 51;
            traineesDataGridView.Size = new Size(1218, 343);
            traineesDataGridView.TabIndex = 0;
            // 
            // traineeNameColumn
            // 
            traineeNameColumn.HeaderText = "Name";
            traineeNameColumn.MinimumWidth = 6;
            traineeNameColumn.Name = "traineeNameColumn";
            traineeNameColumn.Width = 125;
            // 
            // traineeAddressColumn
            // 
            traineeAddressColumn.HeaderText = "Address";
            traineeAddressColumn.MinimumWidth = 6;
            traineeAddressColumn.Name = "traineeAddressColumn";
            traineeAddressColumn.Width = 125;
            // 
            // traineePhoneColumn
            // 
            traineePhoneColumn.HeaderText = "Phone";
            traineePhoneColumn.MinimumWidth = 6;
            traineePhoneColumn.Name = "traineePhoneColumn";
            traineePhoneColumn.Width = 125;
            // 
            // traineeCoursesPanel
            // 
            traineeCoursesPanel.BackColor = Color.White;
            traineeCoursesPanel.Controls.Add(traineeCoursesHeadingLabel);
            traineeCoursesPanel.Controls.Add(traineeCoursesDataGridView);
            traineeCoursesPanel.Controls.Add(traineeTrainingGroupsHeadingLabel);
            traineeCoursesPanel.Controls.Add(traineeTrainingGroupsDataGridView);
            traineeCoursesPanel.Dock = DockStyle.Bottom;
            traineeCoursesPanel.Location = new Point(12, 411);
            traineeCoursesPanel.Name = "traineeCoursesPanel";
            traineeCoursesPanel.Size = new Size(1218, 280);
            traineeCoursesPanel.TabIndex = 1;
            // 
            // traineeCoursesDataGridView
            // 
            traineeCoursesDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            traineeCoursesDataGridView.ColumnHeadersHeight = 29;
            traineeCoursesDataGridView.Columns.AddRange(new DataGridViewColumn[] { traineeCourseNameColumn, traineeRegistrationDateColumn });
            traineeCoursesDataGridView.Location = new Point(0, 34);
            traineeCoursesDataGridView.Name = "traineeCoursesDataGridView";
            traineeCoursesDataGridView.RowHeadersWidth = 51;
            traineeCoursesDataGridView.Size = new Size(1218, 88);
            traineeCoursesDataGridView.TabIndex = 0;
            // 
            // traineeCourseNameColumn
            // 
            traineeCourseNameColumn.HeaderText = "Course";
            traineeCourseNameColumn.MinimumWidth = 6;
            traineeCourseNameColumn.Name = "traineeCourseNameColumn";
            traineeCourseNameColumn.Width = 125;
            // 
            // traineeRegistrationDateColumn
            // 
            traineeRegistrationDateColumn.HeaderText = "Registration Date";
            traineeRegistrationDateColumn.MinimumWidth = 6;
            traineeRegistrationDateColumn.Name = "traineeRegistrationDateColumn";
            traineeRegistrationDateColumn.Width = 125;
            // 
            // traineeCoursesHeadingLabel
            // 
            traineeCoursesHeadingLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            traineeCoursesHeadingLabel.Location = new Point(0, 0);
            traineeCoursesHeadingLabel.Name = "traineeCoursesHeadingLabel";
            traineeCoursesHeadingLabel.Padding = new Padding(8, 0, 0, 0);
            traineeCoursesHeadingLabel.Size = new Size(1218, 34);
            traineeCoursesHeadingLabel.TabIndex = 1;
            traineeCoursesHeadingLabel.Text = "Courses registered by selected trainee";
            // 
            // traineeTrainingGroupsHeadingLabel
            // 
            traineeTrainingGroupsHeadingLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            traineeTrainingGroupsHeadingLabel.Location = new Point(0, 128);
            traineeTrainingGroupsHeadingLabel.Name = "traineeTrainingGroupsHeadingLabel";
            traineeTrainingGroupsHeadingLabel.Padding = new Padding(8, 0, 0, 0);
            traineeTrainingGroupsHeadingLabel.Size = new Size(1218, 30);
            traineeTrainingGroupsHeadingLabel.TabIndex = 2;
            traineeTrainingGroupsHeadingLabel.Text = "Training groups attended by selected trainee";
            // 
            // traineeTrainingGroupsDataGridView
            // 
            traineeTrainingGroupsDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            traineeTrainingGroupsDataGridView.ColumnHeadersHeight = 29;
            traineeTrainingGroupsDataGridView.Columns.AddRange(new DataGridViewColumn[] { traineeTrainingGroupCourseColumn, traineeTrainingGroupTimeColumn, traineeTrainingGroupRoomColumn });
            traineeTrainingGroupsDataGridView.Location = new Point(0, 158);
            traineeTrainingGroupsDataGridView.Name = "traineeTrainingGroupsDataGridView";
            traineeTrainingGroupsDataGridView.RowHeadersWidth = 51;
            traineeTrainingGroupsDataGridView.Size = new Size(1218, 122);
            traineeTrainingGroupsDataGridView.TabIndex = 3;
            // 
            // traineeTrainingGroupCourseColumn
            // 
            traineeTrainingGroupCourseColumn.HeaderText = "Course";
            traineeTrainingGroupCourseColumn.MinimumWidth = 6;
            traineeTrainingGroupCourseColumn.Name = "traineeTrainingGroupCourseColumn";
            traineeTrainingGroupCourseColumn.Width = 125;
            // 
            // traineeTrainingGroupTimeColumn
            // 
            traineeTrainingGroupTimeColumn.HeaderText = "Training Time";
            traineeTrainingGroupTimeColumn.MinimumWidth = 6;
            traineeTrainingGroupTimeColumn.Name = "traineeTrainingGroupTimeColumn";
            traineeTrainingGroupTimeColumn.Width = 125;
            // 
            // traineeTrainingGroupRoomColumn
            // 
            traineeTrainingGroupRoomColumn.HeaderText = "Room";
            traineeTrainingGroupRoomColumn.MinimumWidth = 6;
            traineeTrainingGroupRoomColumn.Name = "traineeTrainingGroupRoomColumn";
            traineeTrainingGroupRoomColumn.Width = 125;
            // 
            // traineeToolbarPanel
            // 
            traineeToolbarPanel.BackColor = Color.White;
            traineeToolbarPanel.Controls.Add(traineeSearchLabel);
            traineeToolbarPanel.Controls.Add(traineeSearchTextBox);
            traineeToolbarPanel.Controls.Add(traineeNameLabel);
            traineeToolbarPanel.Controls.Add(traineeNameTextBox);
            traineeToolbarPanel.Controls.Add(traineeAddressLabel);
            traineeToolbarPanel.Controls.Add(traineeAddressTextBox);
            traineeToolbarPanel.Controls.Add(traineePhoneLabel);
            traineeToolbarPanel.Controls.Add(traineePhoneTextBox);
            traineeToolbarPanel.Controls.Add(addTraineeButton);
            traineeToolbarPanel.Controls.Add(editTraineeButton);
            traineeToolbarPanel.Controls.Add(deleteTraineeButton);
            traineeToolbarPanel.Dock = DockStyle.Top;
            traineeToolbarPanel.Location = new Point(12, 56);
            traineeToolbarPanel.Name = "traineeToolbarPanel";
            traineeToolbarPanel.Size = new Size(1218, 112);
            traineeToolbarPanel.TabIndex = 2;
            // 
            // traineeSearchLabel
            // 
            traineeSearchLabel.Location = new Point(12, 8);
            traineeSearchLabel.Name = "traineeSearchLabel";
            traineeSearchLabel.Size = new Size(150, 20);
            traineeSearchLabel.TabIndex = 0;
            traineeSearchLabel.Text = "Search";
            // 
            // traineeSearchTextBox
            // 
            traineeSearchTextBox.Location = new Point(12, 31);
            traineeSearchTextBox.Name = "traineeSearchTextBox";
            traineeSearchTextBox.PlaceholderText = "Search by name";
            traineeSearchTextBox.Size = new Size(150, 27);
            traineeSearchTextBox.TabIndex = 1;
            // 
            // traineeNameLabel
            // 
            traineeNameLabel.Location = new Point(175, 8);
            traineeNameLabel.Name = "traineeNameLabel";
            traineeNameLabel.Size = new Size(160, 20);
            traineeNameLabel.TabIndex = 2;
            traineeNameLabel.Text = "Name";
            // 
            // traineeNameTextBox
            // 
            traineeNameTextBox.Location = new Point(175, 31);
            traineeNameTextBox.Name = "traineeNameTextBox";
            traineeNameTextBox.Size = new Size(160, 27);
            traineeNameTextBox.TabIndex = 3;
            // 
            // traineeAddressLabel
            // 
            traineeAddressLabel.Location = new Point(348, 8);
            traineeAddressLabel.Name = "traineeAddressLabel";
            traineeAddressLabel.Size = new Size(190, 20);
            traineeAddressLabel.TabIndex = 4;
            traineeAddressLabel.Text = "Address";
            // 
            // traineeAddressTextBox
            // 
            traineeAddressTextBox.Location = new Point(348, 31);
            traineeAddressTextBox.Name = "traineeAddressTextBox";
            traineeAddressTextBox.Size = new Size(190, 27);
            traineeAddressTextBox.TabIndex = 5;
            // 
            // traineePhoneLabel
            // 
            traineePhoneLabel.Location = new Point(551, 8);
            traineePhoneLabel.Name = "traineePhoneLabel";
            traineePhoneLabel.Size = new Size(145, 20);
            traineePhoneLabel.TabIndex = 6;
            traineePhoneLabel.Text = "Phone";
            // 
            // traineePhoneTextBox
            // 
            traineePhoneTextBox.Location = new Point(551, 31);
            traineePhoneTextBox.Name = "traineePhoneTextBox";
            traineePhoneTextBox.Size = new Size(145, 27);
            traineePhoneTextBox.TabIndex = 7;
            // 
            // addTraineeButton
            // 
            addTraineeButton.Location = new Point(12, 68);
            addTraineeButton.Name = "addTraineeButton";
            addTraineeButton.Size = new Size(95, 34);
            addTraineeButton.TabIndex = 8;
            addTraineeButton.Text = "Add";
            addTraineeButton.Click += addTraineeButton_Click;
            // 
            // editTraineeButton
            // 
            editTraineeButton.Location = new Point(116, 68);
            editTraineeButton.Name = "editTraineeButton";
            editTraineeButton.Size = new Size(95, 34);
            editTraineeButton.TabIndex = 9;
            editTraineeButton.Text = "Edit";
            // 
            // deleteTraineeButton
            // 
            deleteTraineeButton.Location = new Point(220, 68);
            deleteTraineeButton.Name = "deleteTraineeButton";
            deleteTraineeButton.Size = new Size(95, 34);
            deleteTraineeButton.TabIndex = 10;
            deleteTraineeButton.Text = "Delete";
            // 
            // traineeTabHeadingLabel
            // 
            traineeTabHeadingLabel.Dock = DockStyle.Top;
            traineeTabHeadingLabel.Location = new Point(12, 12);
            traineeTabHeadingLabel.Name = "traineeTabHeadingLabel";
            traineeTabHeadingLabel.Size = new Size(1218, 44);
            traineeTabHeadingLabel.TabIndex = 3;
            traineeTabHeadingLabel.Text = "Trainee Management";
            // 
            // trainingGroupsTabPage
            // 
            trainingGroupsTabPage.Controls.Add(trainingGroupsDataGridView);
            trainingGroupsTabPage.Controls.Add(trainingGroupToolbarPanel);
            trainingGroupsTabPage.Controls.Add(trainingGroupTabHeadingLabel);
            trainingGroupsTabPage.Location = new Point(4, 29);
            trainingGroupsTabPage.Name = "trainingGroupsTabPage";
            trainingGroupsTabPage.Padding = new Padding(12);
            trainingGroupsTabPage.Size = new Size(192, 67);
            trainingGroupsTabPage.TabIndex = 1;
            trainingGroupsTabPage.Text = "Training Groups";
            // 
            // trainingGroupsDataGridView
            // 
            trainingGroupsDataGridView.ColumnHeadersHeight = 29;
            trainingGroupsDataGridView.Columns.AddRange(new DataGridViewColumn[] { groupCourseColumn, groupTimeColumn, groupRoomColumn });
            trainingGroupsDataGridView.Dock = DockStyle.Fill;
            trainingGroupsDataGridView.Location = new Point(12, 168);
            trainingGroupsDataGridView.Name = "trainingGroupsDataGridView";
            trainingGroupsDataGridView.RowHeadersWidth = 51;
            trainingGroupsDataGridView.Size = new Size(168, 0);
            trainingGroupsDataGridView.TabIndex = 0;
            // 
            // groupCourseColumn
            // 
            groupCourseColumn.HeaderText = "Course";
            groupCourseColumn.MinimumWidth = 6;
            groupCourseColumn.Name = "groupCourseColumn";
            groupCourseColumn.Width = 125;
            // 
            // groupTimeColumn
            // 
            groupTimeColumn.HeaderText = "Training Time";
            groupTimeColumn.MinimumWidth = 6;
            groupTimeColumn.Name = "groupTimeColumn";
            groupTimeColumn.Width = 125;
            // 
            // groupRoomColumn
            // 
            groupRoomColumn.HeaderText = "Room";
            groupRoomColumn.MinimumWidth = 6;
            groupRoomColumn.Name = "groupRoomColumn";
            groupRoomColumn.Width = 125;
            // 
            // trainingGroupToolbarPanel
            // 
            trainingGroupToolbarPanel.BackColor = Color.White;
            trainingGroupToolbarPanel.Controls.Add(groupCourseLabel);
            trainingGroupToolbarPanel.Controls.Add(groupCourseComboBox);
            trainingGroupToolbarPanel.Controls.Add(trainingTimeLabel);
            trainingGroupToolbarPanel.Controls.Add(trainingTimeTextBox);
            trainingGroupToolbarPanel.Controls.Add(trainingRoomLabel);
            trainingGroupToolbarPanel.Controls.Add(trainingRoomTextBox);
            trainingGroupToolbarPanel.Controls.Add(addTrainingGroupButton);
            trainingGroupToolbarPanel.Controls.Add(editTrainingGroupButton);
            trainingGroupToolbarPanel.Controls.Add(deleteTrainingGroupButton);
            trainingGroupToolbarPanel.Dock = DockStyle.Top;
            trainingGroupToolbarPanel.Location = new Point(12, 56);
            trainingGroupToolbarPanel.Name = "trainingGroupToolbarPanel";
            trainingGroupToolbarPanel.Size = new Size(168, 112);
            trainingGroupToolbarPanel.TabIndex = 1;
            // 
            // groupCourseLabel
            // 
            groupCourseLabel.Location = new Point(12, 8);
            groupCourseLabel.Name = "groupCourseLabel";
            groupCourseLabel.Size = new Size(210, 20);
            groupCourseLabel.TabIndex = 0;
            groupCourseLabel.Text = "Course";
            // 
            // groupCourseComboBox
            // 
            groupCourseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            groupCourseComboBox.Location = new Point(12, 31);
            groupCourseComboBox.Name = "groupCourseComboBox";
            groupCourseComboBox.Size = new Size(210, 28);
            groupCourseComboBox.TabIndex = 1;
            // 
            // trainingTimeLabel
            // 
            trainingTimeLabel.Location = new Point(235, 8);
            trainingTimeLabel.Name = "trainingTimeLabel";
            trainingTimeLabel.Size = new Size(190, 20);
            trainingTimeLabel.TabIndex = 2;
            trainingTimeLabel.Text = "Training Time";
            // 
            // trainingTimeTextBox
            // 
            trainingTimeTextBox.Location = new Point(235, 31);
            trainingTimeTextBox.Name = "trainingTimeTextBox";
            trainingTimeTextBox.Size = new Size(190, 27);
            trainingTimeTextBox.TabIndex = 3;
            // 
            // trainingRoomLabel
            // 
            trainingRoomLabel.Location = new Point(438, 8);
            trainingRoomLabel.Name = "trainingRoomLabel";
            trainingRoomLabel.Size = new Size(150, 20);
            trainingRoomLabel.TabIndex = 4;
            trainingRoomLabel.Text = "Room";
            // 
            // trainingRoomTextBox
            // 
            trainingRoomTextBox.Location = new Point(438, 31);
            trainingRoomTextBox.Name = "trainingRoomTextBox";
            trainingRoomTextBox.Size = new Size(150, 27);
            trainingRoomTextBox.TabIndex = 5;
            // 
            // addTrainingGroupButton
            // 
            addTrainingGroupButton.Location = new Point(12, 68);
            addTrainingGroupButton.Name = "addTrainingGroupButton";
            addTrainingGroupButton.Size = new Size(95, 34);
            addTrainingGroupButton.TabIndex = 6;
            addTrainingGroupButton.Text = "Add";
            // 
            // editTrainingGroupButton
            // 
            editTrainingGroupButton.Location = new Point(116, 68);
            editTrainingGroupButton.Name = "editTrainingGroupButton";
            editTrainingGroupButton.Size = new Size(95, 34);
            editTrainingGroupButton.TabIndex = 7;
            editTrainingGroupButton.Text = "Edit";
            // 
            // deleteTrainingGroupButton
            // 
            deleteTrainingGroupButton.Location = new Point(220, 68);
            deleteTrainingGroupButton.Name = "deleteTrainingGroupButton";
            deleteTrainingGroupButton.Size = new Size(95, 34);
            deleteTrainingGroupButton.TabIndex = 8;
            deleteTrainingGroupButton.Text = "Delete";
            // 
            // trainingGroupTabHeadingLabel
            // 
            trainingGroupTabHeadingLabel.Dock = DockStyle.Top;
            trainingGroupTabHeadingLabel.Location = new Point(12, 12);
            trainingGroupTabHeadingLabel.Name = "trainingGroupTabHeadingLabel";
            trainingGroupTabHeadingLabel.Size = new Size(168, 44);
            trainingGroupTabHeadingLabel.TabIndex = 2;
            trainingGroupTabHeadingLabel.Text = "Training Group Management";
            // 
            // courseRegistrationTabPage
            // 
            courseRegistrationTabPage.Controls.Add(courseRegistrationsDataGridView);
            courseRegistrationTabPage.Controls.Add(registrationToolbarPanel);
            courseRegistrationTabPage.Controls.Add(registrationTabHeadingLabel);
            courseRegistrationTabPage.Location = new Point(4, 29);
            courseRegistrationTabPage.Name = "courseRegistrationTabPage";
            courseRegistrationTabPage.Padding = new Padding(12);
            courseRegistrationTabPage.Size = new Size(192, 67);
            courseRegistrationTabPage.TabIndex = 2;
            courseRegistrationTabPage.Text = "Course Registration";
            // 
            // courseRegistrationsDataGridView
            // 
            courseRegistrationsDataGridView.ColumnHeadersHeight = 29;
            courseRegistrationsDataGridView.Columns.AddRange(new DataGridViewColumn[] { registrationGridTraineeColumn, registrationGridCourseColumn, registrationGridDateColumn });
            courseRegistrationsDataGridView.Dock = DockStyle.Fill;
            courseRegistrationsDataGridView.Location = new Point(12, 168);
            courseRegistrationsDataGridView.Name = "courseRegistrationsDataGridView";
            courseRegistrationsDataGridView.RowHeadersWidth = 51;
            courseRegistrationsDataGridView.Size = new Size(168, 0);
            courseRegistrationsDataGridView.TabIndex = 0;
            // 
            // registrationGridTraineeColumn
            // 
            registrationGridTraineeColumn.HeaderText = "Trainee";
            registrationGridTraineeColumn.MinimumWidth = 6;
            registrationGridTraineeColumn.Name = "registrationGridTraineeColumn";
            registrationGridTraineeColumn.Width = 125;
            // 
            // registrationGridCourseColumn
            // 
            registrationGridCourseColumn.HeaderText = "Course";
            registrationGridCourseColumn.MinimumWidth = 6;
            registrationGridCourseColumn.Name = "registrationGridCourseColumn";
            registrationGridCourseColumn.Width = 125;
            // 
            // registrationGridDateColumn
            // 
            registrationGridDateColumn.HeaderText = "Registration Date";
            registrationGridDateColumn.MinimumWidth = 6;
            registrationGridDateColumn.Name = "registrationGridDateColumn";
            registrationGridDateColumn.Width = 125;
            // 
            // registrationToolbarPanel
            // 
            registrationToolbarPanel.BackColor = Color.White;
            registrationToolbarPanel.Controls.Add(registrationTraineeLabel);
            registrationToolbarPanel.Controls.Add(registrationTraineeComboBox);
            registrationToolbarPanel.Controls.Add(registrationCourseLabel);
            registrationToolbarPanel.Controls.Add(registrationCourseComboBox);
            registrationToolbarPanel.Controls.Add(registrationDateLabel);
            registrationToolbarPanel.Controls.Add(registrationDatePicker);
            registrationToolbarPanel.Controls.Add(registerTraineeButton);
            registrationToolbarPanel.Dock = DockStyle.Top;
            registrationToolbarPanel.Location = new Point(12, 56);
            registrationToolbarPanel.Name = "registrationToolbarPanel";
            registrationToolbarPanel.Size = new Size(168, 112);
            registrationToolbarPanel.TabIndex = 1;
            // 
            // registrationTraineeLabel
            // 
            registrationTraineeLabel.Location = new Point(12, 8);
            registrationTraineeLabel.Name = "registrationTraineeLabel";
            registrationTraineeLabel.Size = new Size(230, 20);
            registrationTraineeLabel.TabIndex = 0;
            registrationTraineeLabel.Text = "Trainee";
            // 
            // registrationTraineeComboBox
            // 
            registrationTraineeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            registrationTraineeComboBox.Location = new Point(12, 31);
            registrationTraineeComboBox.Name = "registrationTraineeComboBox";
            registrationTraineeComboBox.Size = new Size(230, 28);
            registrationTraineeComboBox.TabIndex = 1;
            // 
            // registrationCourseLabel
            // 
            registrationCourseLabel.Location = new Point(255, 8);
            registrationCourseLabel.Name = "registrationCourseLabel";
            registrationCourseLabel.Size = new Size(230, 20);
            registrationCourseLabel.TabIndex = 2;
            registrationCourseLabel.Text = "Course";
            // 
            // registrationCourseComboBox
            // 
            registrationCourseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            registrationCourseComboBox.Location = new Point(255, 31);
            registrationCourseComboBox.Name = "registrationCourseComboBox";
            registrationCourseComboBox.Size = new Size(230, 28);
            registrationCourseComboBox.TabIndex = 3;
            // 
            // registrationDateLabel
            // 
            registrationDateLabel.Location = new Point(498, 8);
            registrationDateLabel.Name = "registrationDateLabel";
            registrationDateLabel.Size = new Size(170, 20);
            registrationDateLabel.TabIndex = 4;
            registrationDateLabel.Text = "Registration Date";
            // 
            // registrationDatePicker
            // 
            registrationDatePicker.Format = DateTimePickerFormat.Short;
            registrationDatePicker.Location = new Point(498, 31);
            registrationDatePicker.Name = "registrationDatePicker";
            registrationDatePicker.Size = new Size(170, 27);
            registrationDatePicker.TabIndex = 5;
            // 
            // registerTraineeButton
            // 
            registerTraineeButton.Location = new Point(12, 68);
            registerTraineeButton.Name = "registerTraineeButton";
            registerTraineeButton.Size = new Size(110, 34);
            registerTraineeButton.TabIndex = 6;
            registerTraineeButton.Text = "Register";
            // 
            // registrationTabHeadingLabel
            // 
            registrationTabHeadingLabel.Dock = DockStyle.Top;
            registrationTabHeadingLabel.Location = new Point(12, 12);
            registrationTabHeadingLabel.Name = "registrationTabHeadingLabel";
            registrationTabHeadingLabel.Size = new Size(168, 44);
            registrationTabHeadingLabel.TabIndex = 2;
            registrationTabHeadingLabel.Text = "Course Registration";
            // 
            // groupAllocationTabPage
            // 
            groupAllocationTabPage.Controls.Add(allocationSplitContainer);
            groupAllocationTabPage.Controls.Add(allocationToolbarPanel);
            groupAllocationTabPage.Controls.Add(allocationTabHeadingLabel);
            groupAllocationTabPage.Location = new Point(4, 29);
            groupAllocationTabPage.Name = "groupAllocationTabPage";
            groupAllocationTabPage.Padding = new Padding(12);
            groupAllocationTabPage.Size = new Size(192, 67);
            groupAllocationTabPage.TabIndex = 3;
            groupAllocationTabPage.Text = "Group Allocation";
            // 
            // allocationSplitContainer
            // 
            allocationSplitContainer.Dock = DockStyle.Fill;
            allocationSplitContainer.Location = new Point(12, 168);
            allocationSplitContainer.Name = "allocationSplitContainer";
            // 
            // allocationSplitContainer.Panel1
            // 
            allocationSplitContainer.Panel1.Controls.Add(unassignedTraineesDataGridView);
            allocationSplitContainer.Panel1.Controls.Add(unassignedTraineesHeadingLabel);
            allocationSplitContainer.Panel1MinSize = 250;
            // 
            // allocationSplitContainer.Panel2
            // 
            allocationSplitContainer.Panel2.Controls.Add(assignedTraineesDataGridView);
            allocationSplitContainer.Panel2.Controls.Add(assignedTraineesHeadingLabel);
            allocationSplitContainer.Panel2MinSize = 250;
            allocationSplitContainer.Size = new Size(1092, 500);
            allocationSplitContainer.SplitterDistance = 550;
            allocationSplitContainer.TabIndex = 0;
            // 
            // unassignedTraineesDataGridView
            // 
            unassignedTraineesDataGridView.ColumnHeadersHeight = 29;
            unassignedTraineesDataGridView.Columns.AddRange(new DataGridViewColumn[] { unassignedTraineeNameColumn, unassignedTraineeCourseColumn });
            unassignedTraineesDataGridView.Dock = DockStyle.Fill;
            unassignedTraineesDataGridView.Location = new Point(0, 40);
            unassignedTraineesDataGridView.Name = "unassignedTraineesDataGridView";
            unassignedTraineesDataGridView.RowHeadersWidth = 51;
            unassignedTraineesDataGridView.Size = new Size(550, 460);
            unassignedTraineesDataGridView.TabIndex = 0;
            // 
            // unassignedTraineeNameColumn
            // 
            unassignedTraineeNameColumn.HeaderText = "Trainee";
            unassignedTraineeNameColumn.MinimumWidth = 6;
            unassignedTraineeNameColumn.Name = "unassignedTraineeNameColumn";
            unassignedTraineeNameColumn.Width = 125;
            // 
            // unassignedTraineeCourseColumn
            // 
            unassignedTraineeCourseColumn.HeaderText = "Course";
            unassignedTraineeCourseColumn.MinimumWidth = 6;
            unassignedTraineeCourseColumn.Name = "unassignedTraineeCourseColumn";
            unassignedTraineeCourseColumn.Width = 125;
            // 
            // unassignedTraineesHeadingLabel
            // 
            unassignedTraineesHeadingLabel.Dock = DockStyle.Top;
            unassignedTraineesHeadingLabel.Location = new Point(0, 0);
            unassignedTraineesHeadingLabel.Name = "unassignedTraineesHeadingLabel";
            unassignedTraineesHeadingLabel.Padding = new Padding(8, 0, 0, 0);
            unassignedTraineesHeadingLabel.Size = new Size(550, 40);
            unassignedTraineesHeadingLabel.TabIndex = 1;
            unassignedTraineesHeadingLabel.Text = "Registered trainees not assigned to a group";
            // 
            // assignedTraineesDataGridView
            // 
            assignedTraineesDataGridView.ColumnHeadersHeight = 29;
            assignedTraineesDataGridView.Columns.AddRange(new DataGridViewColumn[] { assignedTraineeNameColumn, assignedTraineeGroupColumn });
            assignedTraineesDataGridView.Dock = DockStyle.Fill;
            assignedTraineesDataGridView.Location = new Point(0, 40);
            assignedTraineesDataGridView.Name = "assignedTraineesDataGridView";
            assignedTraineesDataGridView.RowHeadersWidth = 51;
            assignedTraineesDataGridView.Size = new Size(546, 460);
            assignedTraineesDataGridView.TabIndex = 0;
            // 
            // assignedTraineeNameColumn
            // 
            assignedTraineeNameColumn.HeaderText = "Trainee";
            assignedTraineeNameColumn.MinimumWidth = 6;
            assignedTraineeNameColumn.Name = "assignedTraineeNameColumn";
            assignedTraineeNameColumn.Width = 125;
            // 
            // assignedTraineeGroupColumn
            // 
            assignedTraineeGroupColumn.HeaderText = "Training Group";
            assignedTraineeGroupColumn.MinimumWidth = 6;
            assignedTraineeGroupColumn.Name = "assignedTraineeGroupColumn";
            assignedTraineeGroupColumn.Width = 125;
            // 
            // assignedTraineesHeadingLabel
            // 
            assignedTraineesHeadingLabel.Dock = DockStyle.Top;
            assignedTraineesHeadingLabel.Location = new Point(0, 0);
            assignedTraineesHeadingLabel.Name = "assignedTraineesHeadingLabel";
            assignedTraineesHeadingLabel.Padding = new Padding(8, 0, 0, 0);
            assignedTraineesHeadingLabel.Size = new Size(546, 40);
            assignedTraineesHeadingLabel.TabIndex = 1;
            assignedTraineesHeadingLabel.Text = "Trainees assigned to selected group";
            // 
            // allocationToolbarPanel
            // 
            allocationToolbarPanel.BackColor = Color.White;
            allocationToolbarPanel.Controls.Add(allocationCourseLabel);
            allocationToolbarPanel.Controls.Add(allocationCourseComboBox);
            allocationToolbarPanel.Controls.Add(allocationGroupLabel);
            allocationToolbarPanel.Controls.Add(allocationGroupComboBox);
            allocationToolbarPanel.Controls.Add(assignTraineeButton);
            allocationToolbarPanel.Controls.Add(removeTraineeButton);
            allocationToolbarPanel.Dock = DockStyle.Top;
            allocationToolbarPanel.Location = new Point(12, 56);
            allocationToolbarPanel.Name = "allocationToolbarPanel";
            allocationToolbarPanel.Size = new Size(168, 112);
            allocationToolbarPanel.TabIndex = 1;
            // 
            // allocationCourseLabel
            // 
            allocationCourseLabel.Location = new Point(12, 8);
            allocationCourseLabel.Name = "allocationCourseLabel";
            allocationCourseLabel.Size = new Size(220, 20);
            allocationCourseLabel.TabIndex = 0;
            allocationCourseLabel.Text = "Course";
            // 
            // allocationCourseComboBox
            // 
            allocationCourseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            allocationCourseComboBox.Location = new Point(12, 31);
            allocationCourseComboBox.Name = "allocationCourseComboBox";
            allocationCourseComboBox.Size = new Size(220, 28);
            allocationCourseComboBox.TabIndex = 1;
            // 
            // allocationGroupLabel
            // 
            allocationGroupLabel.Location = new Point(245, 8);
            allocationGroupLabel.Name = "allocationGroupLabel";
            allocationGroupLabel.Size = new Size(220, 20);
            allocationGroupLabel.TabIndex = 2;
            allocationGroupLabel.Text = "Training Group";
            // 
            // allocationGroupComboBox
            // 
            allocationGroupComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            allocationGroupComboBox.Location = new Point(245, 31);
            allocationGroupComboBox.Name = "allocationGroupComboBox";
            allocationGroupComboBox.Size = new Size(220, 28);
            allocationGroupComboBox.TabIndex = 3;
            // 
            // assignTraineeButton
            // 
            assignTraineeButton.Location = new Point(12, 68);
            assignTraineeButton.Name = "assignTraineeButton";
            assignTraineeButton.Size = new Size(100, 34);
            assignTraineeButton.TabIndex = 4;
            assignTraineeButton.Text = "Assign";
            // 
            // removeTraineeButton
            // 
            removeTraineeButton.Location = new Point(121, 68);
            removeTraineeButton.Name = "removeTraineeButton";
            removeTraineeButton.Size = new Size(100, 34);
            removeTraineeButton.TabIndex = 5;
            removeTraineeButton.Text = "Remove";
            // 
            // allocationTabHeadingLabel
            // 
            allocationTabHeadingLabel.Dock = DockStyle.Top;
            allocationTabHeadingLabel.Location = new Point(12, 12);
            allocationTabHeadingLabel.Name = "allocationTabHeadingLabel";
            allocationTabHeadingLabel.Size = new Size(168, 44);
            allocationTabHeadingLabel.TabIndex = 2;
            allocationTabHeadingLabel.Text = "Training Group Allocation";
            // 
            // paymentsTabPage
            // 
            paymentsTabPage.Controls.Add(paymentHistoryDataGridView);
            paymentsTabPage.Controls.Add(paymentToolbarPanel);
            paymentsTabPage.Controls.Add(paymentTabHeadingLabel);
            paymentsTabPage.Location = new Point(4, 29);
            paymentsTabPage.Name = "paymentsTabPage";
            paymentsTabPage.Padding = new Padding(12);
            paymentsTabPage.Size = new Size(192, 67);
            paymentsTabPage.TabIndex = 4;
            paymentsTabPage.Text = "Payments";
            // 
            // paymentHistoryDataGridView
            // 
            paymentHistoryDataGridView.ColumnHeadersHeight = 29;
            paymentHistoryDataGridView.Columns.AddRange(new DataGridViewColumn[] { paymentDateColumn, paymentAmountColumn, paymentCourseColumn, paymentTraineeColumn });
            paymentHistoryDataGridView.Dock = DockStyle.Fill;
            paymentHistoryDataGridView.Location = new Point(12, 214);
            paymentHistoryDataGridView.Name = "paymentHistoryDataGridView";
            paymentHistoryDataGridView.RowHeadersWidth = 51;
            paymentHistoryDataGridView.Size = new Size(168, 0);
            paymentHistoryDataGridView.TabIndex = 0;
            // 
            // paymentDateColumn
            // 
            paymentDateColumn.HeaderText = "Payment Date";
            paymentDateColumn.MinimumWidth = 6;
            paymentDateColumn.Name = "paymentDateColumn";
            paymentDateColumn.Width = 125;
            // 
            // paymentAmountColumn
            // 
            paymentAmountColumn.HeaderText = "Amount";
            paymentAmountColumn.MinimumWidth = 6;
            paymentAmountColumn.Name = "paymentAmountColumn";
            paymentAmountColumn.Width = 125;
            // 
            // paymentCourseColumn
            // 
            paymentCourseColumn.HeaderText = "Course";
            paymentCourseColumn.MinimumWidth = 6;
            paymentCourseColumn.Name = "paymentCourseColumn";
            paymentCourseColumn.Width = 125;
            // 
            // paymentTraineeColumn
            // 
            paymentTraineeColumn.HeaderText = "Trainee";
            paymentTraineeColumn.MinimumWidth = 6;
            paymentTraineeColumn.Name = "paymentTraineeColumn";
            paymentTraineeColumn.Width = 125;
            // 
            // paymentToolbarPanel
            // 
            paymentToolbarPanel.BackColor = Color.White;
            paymentToolbarPanel.Controls.Add(paymentTraineeLabel);
            paymentToolbarPanel.Controls.Add(paymentTraineeComboBox);
            paymentToolbarPanel.Controls.Add(paymentRegistrationLabel);
            paymentToolbarPanel.Controls.Add(paymentRegistrationComboBox);
            paymentToolbarPanel.Controls.Add(paymentDateLabel);
            paymentToolbarPanel.Controls.Add(paymentDatePicker);
            paymentToolbarPanel.Controls.Add(paymentAmountLabel);
            paymentToolbarPanel.Controls.Add(paymentAmountTextBox);
            paymentToolbarPanel.Controls.Add(courseFeeCaptionLabel);
            paymentToolbarPanel.Controls.Add(courseFeeLabel);
            paymentToolbarPanel.Controls.Add(totalPaidCaptionLabel);
            paymentToolbarPanel.Controls.Add(totalPaidLabel);
            paymentToolbarPanel.Controls.Add(remainingBalanceCaptionLabel);
            paymentToolbarPanel.Controls.Add(remainingBalanceLabel);
            paymentToolbarPanel.Controls.Add(recordPaymentButton);
            paymentToolbarPanel.Dock = DockStyle.Top;
            paymentToolbarPanel.Location = new Point(12, 56);
            paymentToolbarPanel.Name = "paymentToolbarPanel";
            paymentToolbarPanel.Size = new Size(168, 158);
            paymentToolbarPanel.TabIndex = 1;
            // 
            // paymentTraineeLabel
            // 
            paymentTraineeLabel.Location = new Point(12, 8);
            paymentTraineeLabel.Name = "paymentTraineeLabel";
            paymentTraineeLabel.Size = new Size(180, 20);
            paymentTraineeLabel.TabIndex = 0;
            paymentTraineeLabel.Text = "Trainee";
            // 
            // paymentTraineeComboBox
            // 
            paymentTraineeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            paymentTraineeComboBox.Location = new Point(12, 31);
            paymentTraineeComboBox.Name = "paymentTraineeComboBox";
            paymentTraineeComboBox.Size = new Size(180, 28);
            paymentTraineeComboBox.TabIndex = 1;
            // 
            // paymentRegistrationLabel
            // 
            paymentRegistrationLabel.Location = new Point(205, 8);
            paymentRegistrationLabel.Name = "paymentRegistrationLabel";
            paymentRegistrationLabel.Size = new Size(210, 20);
            paymentRegistrationLabel.TabIndex = 2;
            paymentRegistrationLabel.Text = "Course Registration";
            // 
            // paymentRegistrationComboBox
            // 
            paymentRegistrationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            paymentRegistrationComboBox.Location = new Point(205, 31);
            paymentRegistrationComboBox.Name = "paymentRegistrationComboBox";
            paymentRegistrationComboBox.Size = new Size(210, 28);
            paymentRegistrationComboBox.TabIndex = 3;
            // 
            // paymentDateLabel
            // 
            paymentDateLabel.Location = new Point(428, 8);
            paymentDateLabel.Name = "paymentDateLabel";
            paymentDateLabel.Size = new Size(150, 20);
            paymentDateLabel.TabIndex = 4;
            paymentDateLabel.Text = "Payment Date";
            // 
            // paymentDatePicker
            // 
            paymentDatePicker.Format = DateTimePickerFormat.Short;
            paymentDatePicker.Location = new Point(428, 31);
            paymentDatePicker.Name = "paymentDatePicker";
            paymentDatePicker.Size = new Size(150, 27);
            paymentDatePicker.TabIndex = 5;
            // 
            // paymentAmountLabel
            // 
            paymentAmountLabel.Location = new Point(591, 8);
            paymentAmountLabel.Name = "paymentAmountLabel";
            paymentAmountLabel.Size = new Size(130, 20);
            paymentAmountLabel.TabIndex = 6;
            paymentAmountLabel.Text = "Amount";
            // 
            // paymentAmountTextBox
            // 
            paymentAmountTextBox.Location = new Point(591, 31);
            paymentAmountTextBox.Name = "paymentAmountTextBox";
            paymentAmountTextBox.Size = new Size(130, 27);
            paymentAmountTextBox.TabIndex = 7;
            // 
            // courseFeeCaptionLabel
            // 
            courseFeeCaptionLabel.Location = new Point(12, 78);
            courseFeeCaptionLabel.Name = "courseFeeCaptionLabel";
            courseFeeCaptionLabel.Size = new Size(125, 20);
            courseFeeCaptionLabel.TabIndex = 8;
            courseFeeCaptionLabel.Text = "Course Fee";
            // 
            // courseFeeLabel
            // 
            courseFeeLabel.Location = new Point(12, 101);
            courseFeeLabel.Name = "courseFeeLabel";
            courseFeeLabel.Size = new Size(125, 24);
            courseFeeLabel.TabIndex = 9;
            courseFeeLabel.Text = "—";
            // 
            // totalPaidCaptionLabel
            // 
            totalPaidCaptionLabel.Location = new Point(150, 78);
            totalPaidCaptionLabel.Name = "totalPaidCaptionLabel";
            totalPaidCaptionLabel.Size = new Size(125, 20);
            totalPaidCaptionLabel.TabIndex = 10;
            totalPaidCaptionLabel.Text = "Total Paid";
            // 
            // totalPaidLabel
            // 
            totalPaidLabel.Location = new Point(150, 101);
            totalPaidLabel.Name = "totalPaidLabel";
            totalPaidLabel.Size = new Size(125, 24);
            totalPaidLabel.TabIndex = 11;
            totalPaidLabel.Text = "—";
            // 
            // remainingBalanceCaptionLabel
            // 
            remainingBalanceCaptionLabel.Location = new Point(288, 78);
            remainingBalanceCaptionLabel.Name = "remainingBalanceCaptionLabel";
            remainingBalanceCaptionLabel.Size = new Size(160, 20);
            remainingBalanceCaptionLabel.TabIndex = 12;
            remainingBalanceCaptionLabel.Text = "Remaining Balance";
            // 
            // remainingBalanceLabel
            // 
            remainingBalanceLabel.Location = new Point(288, 101);
            remainingBalanceLabel.Name = "remainingBalanceLabel";
            remainingBalanceLabel.Size = new Size(160, 24);
            remainingBalanceLabel.TabIndex = 13;
            remainingBalanceLabel.Text = "—";
            // 
            // recordPaymentButton
            // 
            recordPaymentButton.Location = new Point(468, 91);
            recordPaymentButton.Name = "recordPaymentButton";
            recordPaymentButton.Size = new Size(145, 36);
            recordPaymentButton.TabIndex = 14;
            recordPaymentButton.Text = "Record Payment";
            // 
            // paymentTabHeadingLabel
            // 
            paymentTabHeadingLabel.Dock = DockStyle.Top;
            paymentTabHeadingLabel.Location = new Point(12, 12);
            paymentTabHeadingLabel.Name = "paymentTabHeadingLabel";
            paymentTabHeadingLabel.Size = new Size(168, 44);
            paymentTabHeadingLabel.TabIndex = 2;
            paymentTabHeadingLabel.Text = "Payment Management";
            // 
            // SecretaryDashboard
            // 
            ClientSize = new Size(1250, 800);
            Controls.Add(secretaryTabs);
            Controls.Add(dashboardHeaderPanel);
            MinimumSize = new Size(1000, 700);
            Name = "SecretaryDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Secretary Dashboard";
            WindowState = FormWindowState.Maximized;
            dashboardHeaderPanel.ResumeLayout(false);
            secretaryTabs.ResumeLayout(false);
            traineesTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)traineesDataGridView).EndInit();
            traineeCoursesPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)traineeCoursesDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)traineeTrainingGroupsDataGridView).EndInit();
            traineeToolbarPanel.ResumeLayout(false);
            traineeToolbarPanel.PerformLayout();
            trainingGroupsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trainingGroupsDataGridView).EndInit();
            trainingGroupToolbarPanel.ResumeLayout(false);
            trainingGroupToolbarPanel.PerformLayout();
            courseRegistrationTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)courseRegistrationsDataGridView).EndInit();
            registrationToolbarPanel.ResumeLayout(false);
            groupAllocationTabPage.ResumeLayout(false);
            allocationSplitContainer.Panel1.ResumeLayout(false);
            allocationSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)allocationSplitContainer).EndInit();
            allocationSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)unassignedTraineesDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)assignedTraineesDataGridView).EndInit();
            allocationToolbarPanel.ResumeLayout(false);
            paymentsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)paymentHistoryDataGridView).EndInit();
            paymentToolbarPanel.ResumeLayout(false);
            paymentToolbarPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
