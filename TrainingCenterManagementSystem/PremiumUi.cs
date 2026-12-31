using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    internal static class PremiumUi
    {
        private static readonly Color SidebarColor = Color.FromArgb(22, 36, 58);
        private static readonly Color SidebarMuted = Color.FromArgb(166, 181, 202);
        private static readonly Color SidebarActive = Color.FromArgb(39, 57, 84);
        private static readonly Color AccentBlue = Color.FromArgb(72, 131, 224);
        private static readonly Color Surface = Color.White;
        private static readonly Color Canvas = Color.FromArgb(241, 245, 250);
        private static readonly Color MainText = Color.FromArgb(37, 51, 72);
        private static readonly Color SubtleBorder = Color.FromArgb(224, 231, 240);

        internal static void ApplyDashboardStyle(
            Form form,
            TabControl tabs,
            Panel header,
            Label title,
            string[] sectionNames)
        {
            UiFactory.ApplyDashboardStyle(form);
            form.BackColor = Canvas;
            StyleRoundedSurfaces(form.Controls);
            StyleRoundedButtons(form.Controls);

            Panel rootPanel = new Panel();
            rootPanel.Dock = DockStyle.Fill;
            rootPanel.BackColor = Canvas;

            Panel sidebar = CreateSidebar(tabs, sectionNames);
            Panel workspace = new Panel();
            workspace.BackColor = Canvas;
            workspace.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            form.Controls.Remove(tabs);
            form.Controls.Remove(header);

            header.Height = 66;
            header.BackColor = Surface;
            header.Padding = new Padding(18, 8, 14, 8);
            title.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            title.ForeColor = MainText;
            title.Location = new Point(18, 8);
            title.Size = new Size(560, 48);
            header.Paint += DrawHeaderBorder;

            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(1, 1);
            tabs.Padding = Point.Empty;
            tabs.Margin = Padding.Empty;

            workspace.Controls.Add(tabs);
            workspace.Controls.Add(header);
            rootPanel.Controls.Add(workspace);
            rootPanel.Controls.Add(sidebar);
            form.Controls.Add(rootPanel);
            rootPanel.Resize += (sender, e) => LayoutDashboard(rootPanel, sidebar, workspace, header, tabs);
            LayoutDashboard(rootPanel, sidebar, workspace, header, tabs);
            rootPanel.BringToFront();
        }

        private static void LayoutDashboard(
            Panel rootPanel,
            Panel sidebar,
            Panel workspace,
            Panel header,
            TabControl tabs)
        {
            int sidebarWidth = 238;
            int workspaceWidth = Math.Max(0, rootPanel.ClientSize.Width - sidebarWidth);
            int contentWidth = Math.Max(0, workspaceWidth - 36);
            int contentHeight = Math.Max(0, rootPanel.ClientSize.Height - 106);

            sidebar.SetBounds(0, 0, sidebarWidth, rootPanel.ClientSize.Height);
            workspace.SetBounds(sidebarWidth, 0, workspaceWidth, rootPanel.ClientSize.Height);
            header.SetBounds(18, 14, contentWidth, 66);
            tabs.SetBounds(18, 88, contentWidth, contentHeight);
        }

        private static Panel CreateSidebar(TabControl tabs, string[] sectionNames)
        {
            Panel sidebar = new Panel();
            sidebar.Name = "premiumNavigationSidebar";
            sidebar.Width = 238;
            sidebar.BackColor = SidebarColor;
            sidebar.Padding = new Padding(18, 22, 18, 18);

            Panel brandBadge = new Panel();
            brandBadge.BackColor = AccentBlue;
            brandBadge.Location = new Point(18, 24);
            brandBadge.Size = new Size(42, 42);
            brandBadge.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            SetRoundedRegion(brandBadge, 12);
            brandBadge.Resize += (sender, e) => SetRoundedRegion(brandBadge, 12);

            Label brandMark = new Label();
            brandMark.Text = "T";
            brandMark.Dock = DockStyle.Fill;
            brandMark.TextAlign = ContentAlignment.MiddleCenter;
            brandMark.ForeColor = Color.White;
            brandMark.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            brandBadge.Controls.Add(brandMark);

            Label brandName = new Label();
            brandName.Text = "TCMS";
            brandName.Location = new Point(72, 23);
            brandName.Size = new Size(130, 25);
            brandName.ForeColor = Color.White;
            brandName.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);

            Label brandDescription = new Label();
            brandDescription.Text = "TRAINING CENTER";
            brandDescription.Location = new Point(73, 48);
            brandDescription.Size = new Size(140, 18);
            brandDescription.ForeColor = SidebarMuted;
            brandDescription.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);

            Panel separator = new Panel();
            separator.BackColor = Color.FromArgb(53, 69, 92);
            separator.Location = new Point(18, 88);
            separator.Size = new Size(202, 1);
            separator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Label sectionHeading = new Label();
            sectionHeading.Text = "WORKSPACE";
            sectionHeading.Location = new Point(21, 112);
            sectionHeading.Size = new Size(190, 22);
            sectionHeading.ForeColor = SidebarMuted;
            sectionHeading.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);

            Panel navigationPanel = new Panel();
            navigationPanel.Location = new Point(12, 144);
            navigationPanel.Size = new Size(214, Math.Max(100, sectionNames.Length * 48));
            navigationPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            navigationPanel.BackColor = SidebarColor;

            List<Button> navigationButtons = new List<Button>();
            for (int sectionIndex = 0; sectionIndex < sectionNames.Length; sectionIndex++)
            {
                Button navigationButton = new Button();
                navigationButton.Text = sectionNames[sectionIndex];
                navigationButton.Tag = sectionIndex;
                navigationButton.Name = "premiumNavigationButton" + sectionIndex;
                navigationButton.Location = new Point(0, sectionIndex * 48);
                navigationButton.Size = new Size(214, 42);
                navigationButton.TextAlign = ContentAlignment.MiddleLeft;
                navigationButton.Padding = new Padding(14, 0, 8, 0);
                navigationButton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                navigationButton.FlatStyle = FlatStyle.Flat;
                navigationButton.FlatAppearance.BorderSize = 0;
                navigationButton.Cursor = Cursors.Hand;
                navigationButton.Click += (sender, e) =>
                {
                    if (sender is Button selectedButton && selectedButton.Tag is int selectedIndex)
                    {
                        tabs.SelectedIndex = selectedIndex;
                    }
                };
                SetNavigationButtonStyle(navigationButton, sectionIndex == tabs.SelectedIndex);
                navigationButton.Resize += (sender, e) => SetRoundedRegion(navigationButton, 8);
                navigationPanel.Controls.Add(navigationButton);
                navigationButtons.Add(navigationButton);
            }

            tabs.SelectedIndexChanged += (sender, e) => UpdateNavigationButtons(tabs, navigationButtons);

            Label footer = new Label();
            footer.Text = "TRAINING CENTER MANAGEMENT SYSTEM";
            footer.Location = new Point(21, 0);
            footer.Size = new Size(190, 36);
            footer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            footer.ForeColor = SidebarMuted;
            footer.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            footer.TextAlign = ContentAlignment.MiddleLeft;

            sidebar.Controls.Add(brandBadge);
            sidebar.Controls.Add(brandName);
            sidebar.Controls.Add(brandDescription);
            sidebar.Controls.Add(separator);
            sidebar.Controls.Add(sectionHeading);
            sidebar.Controls.Add(navigationPanel);
            sidebar.Controls.Add(footer);
            sidebar.Resize += (sender, e) => footer.Top = sidebar.ClientSize.Height - footer.Height - 8;
            footer.Top = sidebar.ClientSize.Height - footer.Height - 8;

            return sidebar;
        }

        private static void UpdateNavigationButtons(TabControl tabs, List<Button> buttons)
        {
            foreach (Button button in buttons)
            {
                if (button.Tag is int buttonIndex)
                {
                    SetNavigationButtonStyle(button, buttonIndex == tabs.SelectedIndex);
                }
            }
        }

        private static void SetNavigationButtonStyle(Button button, bool selected)
        {
            button.BackColor = selected ? SidebarActive : SidebarColor;
            button.ForeColor = selected ? Color.White : SidebarMuted;
            button.FlatAppearance.MouseOverBackColor = selected
                ? SidebarActive
                : Color.FromArgb(31, 47, 70);
            button.FlatAppearance.MouseDownBackColor = SidebarActive;
            SetRoundedRegion(button, 8);
        }

        internal static void ApplyLoginStyle(Form form)
        {
            UiFactory.ApplyLoginStyle(form);
            StyleRoundedSurfaces(form.Controls);
            StyleRoundedButtons(form.Controls);
            form.BackColor = Canvas;
            form.ClientSize = new Size(1160, 720);
            form.MinimumSize = new Size(1000, 660);
            form.StartPosition = FormStartPosition.CenterScreen;

            Control? cardControl = FindControl(form, "loginCardPanel");
            if (!(cardControl is Panel card))
            {
                return;
            }

            card.Size = new Size(500, 560);
            card.Padding = new Padding(34);
            card.BackColor = Surface;
            SetRoundedRegion(card, 18);
            card.Resize += (sender, e) => SetRoundedRegion(card, 18);

            Panel heroPanel = CreateLoginHero();
            form.Controls.Add(heroPanel);
            heroPanel.BringToFront();
            card.BringToFront();

            form.Resize += (sender, e) => LayoutLoginForm(form, heroPanel, card);
            LayoutLoginForm(form, heroPanel, card);
        }

        private static Panel CreateLoginHero()
        {
            Panel heroPanel = new Panel();
            heroPanel.Name = "loginHeroPanel";
            heroPanel.BackColor = SidebarColor;
            SetRoundedRegion(heroPanel, 18);
            heroPanel.Resize += (sender, e) => SetRoundedRegion(heroPanel, 18);

            Label eyebrow = new Label();
            eyebrow.Text = "TRAINING CENTER / OPERATIONS";
            eyebrow.Name = "loginHeroEyebrowLabel";
            eyebrow.ForeColor = Color.FromArgb(179, 201, 230);
            eyebrow.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            eyebrow.Location = new Point(34, 144);
            eyebrow.Size = new Size(390, 24);

            Label heading = new Label();
            heading.Text = "Learning that\nmoves you forward.";
            heading.Name = "loginHeroHeadingLabel";
            heading.ForeColor = Color.White;
            heading.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            heading.Location = new Point(32, 184);
            heading.Size = new Size(410, 112);

            Label description = new Label();
            description.Text = "Bring courses, people, groups, and payments together in one clear workspace.";
            description.Name = "loginHeroDescriptionLabel";
            description.ForeColor = SidebarMuted;
            description.Font = new Font("Segoe UI", 11F);
            description.Location = new Point(34, 316);
            description.Size = new Size(390, 74);

            Panel accentLine = new Panel();
            accentLine.BackColor = AccentBlue;
            accentLine.Location = new Point(34, 416);
            accentLine.Size = new Size(54, 4);

            Label footer = new Label();
            footer.Text = "One workspace. Every training detail.";
            footer.Name = "loginHeroFooterLabel";
            footer.ForeColor = Color.FromArgb(209, 220, 236);
            footer.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            footer.Location = new Point(34, 438);
            footer.Size = new Size(390, 28);

            Panel badge = new Panel();
            badge.BackColor = AccentBlue;
            badge.Location = new Point(34, 40);
            badge.Size = new Size(48, 48);
            SetRoundedRegion(badge, 12);
            badge.Resize += (sender, e) => SetRoundedRegion(badge, 12);

            Label badgeText = new Label();
            badgeText.Text = "T";
            badgeText.Dock = DockStyle.Fill;
            badgeText.TextAlign = ContentAlignment.MiddleCenter;
            badgeText.ForeColor = Color.White;
            badgeText.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            badge.Controls.Add(badgeText);

            Label brand = new Label();
            brand.Text = "TCMS";
            brand.ForeColor = Color.White;
            brand.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            brand.Location = new Point(96, 42);
            brand.Size = new Size(180, 26);

            Label brandSubheading = new Label();
            brandSubheading.Text = "TRAINING CENTER MANAGEMENT";
            brandSubheading.ForeColor = SidebarMuted;
            brandSubheading.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            brandSubheading.Location = new Point(97, 67);
            brandSubheading.Size = new Size(280, 20);

            heroPanel.Controls.Add(eyebrow);
            heroPanel.Controls.Add(heading);
            heroPanel.Controls.Add(description);
            heroPanel.Controls.Add(accentLine);
            heroPanel.Controls.Add(footer);
            heroPanel.Controls.Add(badge);
            heroPanel.Controls.Add(brand);
            heroPanel.Controls.Add(brandSubheading);
            return heroPanel;
        }

        private static void LayoutLoginForm(Form form, Panel heroPanel, Panel card)
        {
            int cardWidth = Math.Min(500, (form.ClientSize.Width - 150) / 2);
            int cardHeight = form.ClientSize.Height - 96;
            int horizontalMargin = Math.Max(36, (form.ClientSize.Width - cardWidth * 2 - 48) / 2);
            int top = (form.ClientSize.Height - cardHeight) / 2;

            card.Size = new Size(cardWidth, cardHeight);
            card.Location = new Point(form.ClientSize.Width - horizontalMargin - cardWidth, top);
            heroPanel.Size = new Size(cardWidth, cardHeight);
            heroPanel.Location = new Point(horizontalMargin, top);

            int fieldWidth = cardWidth - 68;
            SetControlBounds(card, "applicationTitleLabel", 34, 40, fieldWidth, 58);
            SetControlBounds(card, "loginSubtitleLabel", 36, 103, fieldWidth, 42);
            SetControlBounds(card, "usernameLabel", 36, 170, fieldWidth, 24);
            SetControlBounds(card, "usernameTextBox", 34, 197, fieldWidth, 38);
            SetControlBounds(card, "passwordLabel", 36, 258, fieldWidth, 24);
            SetControlBounds(card, "passwordTextBox", 34, 285, fieldWidth, 38);
            SetControlBounds(card, "loginButton", 34, 360, fieldWidth, 48);
            SetControlBounds(card, "exitButton", 34, 425, 110, 40);
            SetControlBounds(heroPanel, "loginHeroEyebrowLabel", 34, 144, cardWidth - 68, 24);
            SetControlBounds(heroPanel, "loginHeroHeadingLabel", 32, 184, cardWidth - 64, 112);
            SetControlBounds(heroPanel, "loginHeroDescriptionLabel", 34, 316, cardWidth - 68, 74);
            SetControlBounds(heroPanel, "loginHeroFooterLabel", 34, 438, cardWidth - 68, 28);

            SetAnchor(card, "applicationTitleLabel", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "loginSubtitleLabel", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "usernameLabel", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "usernameTextBox", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "passwordLabel", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "passwordTextBox", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "loginButton", AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            SetAnchor(card, "exitButton", AnchorStyles.Top | AnchorStyles.Left);
        }

        private static void SetControlBounds(Control parent, string name, int x, int y, int width, int height)
        {
            Control? control = FindControl(parent, name);
            if (control != null)
            {
                control.SetBounds(x, y, width, height);
            }
        }

        private static void SetAnchor(Control parent, string name, AnchorStyles anchor)
        {
            Control? control = FindControl(parent, name);
            if (control != null)
            {
                control.Anchor = anchor;
            }
        }

        private static void StyleRoundedSurfaces(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Panel panel &&
                    (panel.Name.EndsWith("ToolbarPanel") || panel.Name.EndsWith("CoursesPanel")))
                {
                    SetRoundedRegion(panel, 12);
                    panel.Resize += (sender, e) => SetRoundedRegion(panel, 12);
                }
                else if (control is Label label &&
                         (label.Name == "reportTotalsSummaryLabel" ||
                          label.Name == "highestRegistrationsSummaryLabel"))
                {
                    label.BorderStyle = BorderStyle.FixedSingle;
                    SetRoundedRegion(label, 10);
                    label.Resize += (sender, e) => SetRoundedRegion(label, 10);
                }

                if (control.HasChildren)
                {
                    StyleRoundedSurfaces(control.Controls);
                }
            }
        }

        private static void StyleRoundedButtons(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button button)
                {
                    SetRoundedRegion(button, 8);
                    button.Resize += (sender, e) => SetRoundedRegion(button, 8);
                }

                if (control.HasChildren)
                {
                    StyleRoundedButtons(control.Controls);
                }
            }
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

        private static void DrawHeaderBorder(object? sender, PaintEventArgs e)
        {
            if (!(sender is Control header))
            {
                return;
            }

            using (Pen borderPen = new Pen(SubtleBorder))
            {
                e.Graphics.DrawLine(borderPen, 0, header.Height - 1, header.Width, header.Height - 1);
            }
        }

        private static void SetRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            int diameter = radius * 2;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(control.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(control.Width - diameter, control.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, control.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }
    }
}
