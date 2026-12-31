using System.Drawing;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    internal static class UiFactory
    {
        internal static readonly Color Navy = Color.FromArgb(29, 45, 70);
        internal static readonly Color Accent = Color.FromArgb(55, 111, 214);
        internal static readonly Color Canvas = Color.FromArgb(244, 247, 251);
        internal static readonly Color Text = Color.FromArgb(45, 55, 72);
        internal static readonly Color Muted = Color.FromArgb(111, 123, 140);
        private static readonly Color Border = Color.FromArgb(220, 226, 235);
        private static readonly Color SoftBlue = Color.FromArgb(232, 240, 252);
        private static readonly Color Danger = Color.FromArgb(190, 65, 73);

        internal static void ApplyFormStyle(Form form)
        {
            form.BackColor = Canvas;
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleMode = AutoScaleMode.Font;
        }

        internal static void ApplyDashboardStyle(Form form)
        {
            ApplyFormStyle(form);
            StyleControls(form.Controls);
        }

        internal static void ApplyLoginStyle(Form form)
        {
            ApplyFormStyle(form);
            StyleControls(form.Controls);

            Control? card = FindControl(form, "loginCardPanel");
            if (card is Panel loginCardPanel)
            {
                loginCardPanel.BackColor = Color.White;
                loginCardPanel.Padding = new Padding(36);
                loginCardPanel.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is DataGridView grid)
                {
                    StyleGrid(grid);
                }
                else if (control is Button button)
                {
                    StyleActionButton(button);
                }
                else if (control is TextBox textBox)
                {
                    StyleTextBox(textBox);
                }
                else if (control is ComboBox comboBox)
                {
                    StyleComboBox(comboBox);
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Font = new Font("Segoe UI", 9F);
                    dateTimePicker.CalendarForeColor = Text;
                }
                else if (control is Label label)
                {
                    StyleLabel(label);
                }
                else if (control is TabControl tabControl)
                {
                    StyleTabs(tabControl);
                    tabControl.BackColor = Canvas;
                }
                else if (control is TabPage tabPage)
                {
                    tabPage.BackColor = Canvas;
                }
                else if (control is Panel panel)
                {
                    StylePanel(panel);
                }
                else if (control is SplitContainer splitContainer)
                {
                    splitContainer.BackColor = Canvas;
                }

                if (control.HasChildren)
                {
                    StyleControls(control.Controls);
                }
            }
        }

        private static void StylePanel(Panel panel)
        {
            if (panel.Name == "dashboardHeaderPanel")
            {
                panel.BackColor = Navy;
            }
            else if (panel.Name == "loginCardPanel" ||
                     panel.Name.EndsWith("ToolbarPanel") ||
                     panel.Name.EndsWith("CoursesPanel"))
            {
                panel.BackColor = Color.White;
            }
        }

        private static void StyleLabel(Label label)
        {
            label.Font = new Font("Segoe UI", 9F);
            label.ForeColor = Text;

            if (label.Name == "dashboardTitleLabel")
            {
                label.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);
                label.ForeColor = Color.White;
            }
            else if (label.Name == "applicationTitleLabel")
            {
                label.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
                label.ForeColor = Navy;
            }
            else if (label.Name.Contains("Heading") || label.Name.Contains("TabHeading"))
            {
                label.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
                label.ForeColor = Navy;
            }
            else if (label.Name == "reportTotalsSummaryLabel" ||
                     label.Name == "highestRegistrationsSummaryLabel")
            {
                label.BackColor = SoftBlue;
                label.ForeColor = Navy;
                label.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
                label.Padding = new Padding(10);
            }
            else if (label.Name == "loginSubtitleLabel")
            {
                label.ForeColor = Muted;
                label.Font = new Font("Segoe UI", 10F);
            }
            else if (label.Name.EndsWith("CaptionLabel"))
            {
                label.ForeColor = Muted;
                label.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }
        }

        private static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Color.White;
            textBox.ForeColor = Text;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 9F);
        }

        private static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = Text;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = new Font("Segoe UI", 9F);
        }

        private static void StyleActionButton(Button button)
        {
            bool primary = button.Name == "loginButton" ||
                           button.Name.StartsWith("add") ||
                           button.Name.StartsWith("register") ||
                           button.Name.StartsWith("assign") ||
                           button.Name.StartsWith("record");
            bool danger = button.Name.StartsWith("delete") || button.Name.StartsWith("remove");

            StyleButton(button, primary);
            if (danger)
            {
                button.BackColor = Color.White;
                button.ForeColor = Danger;
                button.FlatAppearance.BorderColor = Color.FromArgb(232, 190, 193);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 240, 241);
            }

            button.Height = Math.Max(button.Height, 36);
        }

        private static Control? FindControl(Control parent, string name)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name == name)
                {
                    return control;
                }

                Control? foundControl = FindControl(control, name);
                if (foundControl != null)
                {
                    return foundControl;
                }
            }

            return null;
        }

        internal static void StyleButton(Button button, bool primary = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            if (primary)
            {
                button.BackColor = Accent;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderColor = Accent;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 95, 190);
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Text;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 249, 252);
            }

            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 1;
        }

        internal static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 36;
            grid.Font = new Font("Segoe UI", 9F);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 229, 250);
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 253);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;
        }

        internal static void StyleTabs(TabControl tabs)
        {
            tabs.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            tabs.Padding = new Point(14, 7);
        }

        internal static void StyleHeading(Label label, bool large = false)
        {
            label.ForeColor = Navy;
            if (large)
            {
                label.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            }
            else
            {
                label.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            }
        }

        internal static void StyleFieldLabel(Label label)
        {
            label.ForeColor = Text;
            label.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        }
    }
}
