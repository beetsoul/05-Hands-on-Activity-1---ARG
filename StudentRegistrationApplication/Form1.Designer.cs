namespace StudentRegistrationApplication
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.studentapplicationform = new System.Windows.Forms.Label();
            this.lastname = new System.Windows.Forms.Label();
            this.firstname = new System.Windows.Forms.Label();
            this.middlename = new System.Windows.Forms.Label();
            this.lastnameBox = new System.Windows.Forms.TextBox();
            this.firstnameBox = new System.Windows.Forms.TextBox();
            this.middlenameBox = new System.Windows.Forms.TextBox();
            this.gender = new System.Windows.Forms.Label();
            this.maleBtn = new System.Windows.Forms.RadioButton();
            this.femaleBtn = new System.Windows.Forms.RadioButton();
            this.dateofmonth = new System.Windows.Forms.Label();
            this.day = new System.Windows.Forms.Label();
            this.month = new System.Windows.Forms.Label();
            this.year = new System.Windows.Forms.Label();
            this.dayComboBox = new System.Windows.Forms.ComboBox();
            this.monthComboBox = new System.Windows.Forms.ComboBox();
            this.yearComboBox = new System.Windows.Forms.ComboBox();
            this.registerButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // studentapplicationform
            // 
            this.studentapplicationform.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.studentapplicationform.AutoSize = true;
            this.studentapplicationform.BackColor = System.Drawing.Color.Transparent;
            this.studentapplicationform.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentapplicationform.Location = new System.Drawing.Point(40, 18);
            this.studentapplicationform.Name = "studentapplicationform";
            this.studentapplicationform.Size = new System.Drawing.Size(196, 21);
            this.studentapplicationform.TabIndex = 0;
            this.studentapplicationform.Text = "Student Registration Form";
            this.studentapplicationform.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lastname
            // 
            this.lastname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lastname.AutoSize = true;
            this.lastname.BackColor = System.Drawing.Color.Transparent;
            this.lastname.Font = new System.Drawing.Font("Sitka Heading", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastname.Location = new System.Drawing.Point(12, 66);
            this.lastname.Name = "lastname";
            this.lastname.Size = new System.Drawing.Size(81, 23);
            this.lastname.TabIndex = 1;
            this.lastname.Text = "LastName";
            // 
            // firstname
            // 
            this.firstname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.firstname.AutoSize = true;
            this.firstname.BackColor = System.Drawing.Color.Transparent;
            this.firstname.Font = new System.Drawing.Font("Sitka Heading", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstname.Location = new System.Drawing.Point(12, 136);
            this.firstname.Name = "firstname";
            this.firstname.Size = new System.Drawing.Size(85, 23);
            this.firstname.TabIndex = 2;
            this.firstname.Text = "FirstName";
            // 
            // middlename
            // 
            this.middlename.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.middlename.AutoSize = true;
            this.middlename.BackColor = System.Drawing.Color.Transparent;
            this.middlename.Font = new System.Drawing.Font("Sitka Heading", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.middlename.Location = new System.Drawing.Point(12, 214);
            this.middlename.Name = "middlename";
            this.middlename.Size = new System.Drawing.Size(101, 23);
            this.middlename.TabIndex = 3;
            this.middlename.Text = "MiddleName";
            // 
            // lastnameBox
            // 
            this.lastnameBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lastnameBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5F);
            this.lastnameBox.Location = new System.Drawing.Point(12, 92);
            this.lastnameBox.Name = "lastnameBox";
            this.lastnameBox.Size = new System.Drawing.Size(262, 25);
            this.lastnameBox.TabIndex = 4;
            // 
            // firstnameBox
            // 
            this.firstnameBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.firstnameBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5F);
            this.firstnameBox.Location = new System.Drawing.Point(12, 162);
            this.firstnameBox.Name = "firstnameBox";
            this.firstnameBox.Size = new System.Drawing.Size(262, 25);
            this.firstnameBox.TabIndex = 5;
            // 
            // middlenameBox
            // 
            this.middlenameBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.middlenameBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.5F);
            this.middlenameBox.Location = new System.Drawing.Point(12, 240);
            this.middlenameBox.Name = "middlenameBox";
            this.middlenameBox.Size = new System.Drawing.Size(262, 25);
            this.middlenameBox.TabIndex = 6;
            // 
            // gender
            // 
            this.gender.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gender.AutoSize = true;
            this.gender.BackColor = System.Drawing.Color.Transparent;
            this.gender.Font = new System.Drawing.Font("Sitka Heading", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gender.Location = new System.Drawing.Point(11, 282);
            this.gender.Name = "gender";
            this.gender.Size = new System.Drawing.Size(67, 23);
            this.gender.TabIndex = 7;
            this.gender.Text = "Gender:";
            // 
            // maleBtn
            // 
            this.maleBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.maleBtn.AutoSize = true;
            this.maleBtn.BackColor = System.Drawing.Color.Transparent;
            this.maleBtn.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maleBtn.Location = new System.Drawing.Point(84, 282);
            this.maleBtn.Name = "maleBtn";
            this.maleBtn.Size = new System.Drawing.Size(62, 25);
            this.maleBtn.TabIndex = 8;
            this.maleBtn.TabStop = true;
            this.maleBtn.Text = "Male";
            this.maleBtn.UseVisualStyleBackColor = false;
            // 
            // femaleBtn
            // 
            this.femaleBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.femaleBtn.AutoSize = true;
            this.femaleBtn.BackColor = System.Drawing.Color.Transparent;
            this.femaleBtn.Font = new System.Drawing.Font("Sitka Subheading", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.femaleBtn.Location = new System.Drawing.Point(152, 282);
            this.femaleBtn.Name = "femaleBtn";
            this.femaleBtn.Size = new System.Drawing.Size(79, 25);
            this.femaleBtn.TabIndex = 9;
            this.femaleBtn.TabStop = true;
            this.femaleBtn.Text = "Female";
            this.femaleBtn.UseVisualStyleBackColor = false;
            // 
            // dateofmonth
            // 
            this.dateofmonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dateofmonth.AutoSize = true;
            this.dateofmonth.BackColor = System.Drawing.Color.Transparent;
            this.dateofmonth.Font = new System.Drawing.Font("Sitka Heading", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateofmonth.Location = new System.Drawing.Point(12, 326);
            this.dateofmonth.Name = "dateofmonth";
            this.dateofmonth.Size = new System.Drawing.Size(102, 23);
            this.dateofmonth.TabIndex = 10;
            this.dateofmonth.Text = "Date of Birth";
            // 
            // day
            // 
            this.day.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.day.AutoSize = true;
            this.day.BackColor = System.Drawing.Color.Transparent;
            this.day.Font = new System.Drawing.Font("Sitka Heading", 8F, System.Drawing.FontStyle.Bold);
            this.day.Location = new System.Drawing.Point(31, 349);
            this.day.Name = "day";
            this.day.Size = new System.Drawing.Size(26, 16);
            this.day.TabIndex = 11;
            this.day.Text = "Day";
            // 
            // month
            // 
            this.month.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.month.AutoSize = true;
            this.month.BackColor = System.Drawing.Color.Transparent;
            this.month.Font = new System.Drawing.Font("Sitka Heading", 8F, System.Drawing.FontStyle.Bold);
            this.month.Location = new System.Drawing.Point(119, 349);
            this.month.Name = "month";
            this.month.Size = new System.Drawing.Size(38, 16);
            this.month.TabIndex = 12;
            this.month.Text = "Month";
            // 
            // year
            // 
            this.year.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.year.AutoSize = true;
            this.year.BackColor = System.Drawing.Color.Transparent;
            this.year.Font = new System.Drawing.Font("Sitka Heading", 8F, System.Drawing.FontStyle.Bold);
            this.year.Location = new System.Drawing.Point(215, 349);
            this.year.Name = "year";
            this.year.Size = new System.Drawing.Size(29, 16);
            this.year.TabIndex = 13;
            this.year.Text = "Year";
            // 
            // dayComboBox
            // 
            this.dayComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dayComboBox.FormattingEnabled = true;
            this.dayComboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.dayComboBox.Location = new System.Drawing.Point(11, 368);
            this.dayComboBox.Name = "dayComboBox";
            this.dayComboBox.Size = new System.Drawing.Size(81, 21);
            this.dayComboBox.TabIndex = 14;
            // 
            // monthComboBox
            // 
            this.monthComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.monthComboBox.FormattingEnabled = true;
            this.monthComboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.monthComboBox.Location = new System.Drawing.Point(98, 368);
            this.monthComboBox.Name = "monthComboBox";
            this.monthComboBox.Size = new System.Drawing.Size(81, 21);
            this.monthComboBox.TabIndex = 15;
            // 
            // yearComboBox
            // 
            this.yearComboBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.yearComboBox.FormattingEnabled = true;
            this.yearComboBox.Location = new System.Drawing.Point(185, 368);
            this.yearComboBox.Name = "yearComboBox";
            this.yearComboBox.Size = new System.Drawing.Size(81, 21);
            this.yearComboBox.TabIndex = 16;
            // 
            // registerButton
            // 
            this.registerButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.registerButton.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.registerButton.Font = new System.Drawing.Font("Sitka Heading", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerButton.Location = new System.Drawing.Point(11, 402);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(168, 35);
            this.registerButton.TabIndex = 17;
            this.registerButton.Text = "Register Now!";
            this.registerButton.UseVisualStyleBackColor = false;
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::StudentRegistrationApplication.Properties.Resources.Cartoon_School_Enrollment_New_Poster_Background_Material_Wallpaper_Image_For_Free_Download___Pngtree;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(286, 450);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.yearComboBox);
            this.Controls.Add(this.monthComboBox);
            this.Controls.Add(this.dayComboBox);
            this.Controls.Add(this.year);
            this.Controls.Add(this.month);
            this.Controls.Add(this.day);
            this.Controls.Add(this.dateofmonth);
            this.Controls.Add(this.femaleBtn);
            this.Controls.Add(this.maleBtn);
            this.Controls.Add(this.gender);
            this.Controls.Add(this.middlenameBox);
            this.Controls.Add(this.firstnameBox);
            this.Controls.Add(this.lastnameBox);
            this.Controls.Add(this.middlename);
            this.Controls.Add(this.firstname);
            this.Controls.Add(this.lastname);
            this.Controls.Add(this.studentapplicationform);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.Text = "Student Registration Application";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label studentapplicationform;
        private System.Windows.Forms.Label lastname;
        private System.Windows.Forms.Label firstname;
        private System.Windows.Forms.Label middlename;
        private System.Windows.Forms.TextBox lastnameBox;
        private System.Windows.Forms.TextBox firstnameBox;
        private System.Windows.Forms.TextBox middlenameBox;
        private System.Windows.Forms.Label gender;
        private System.Windows.Forms.RadioButton maleBtn;
        private System.Windows.Forms.RadioButton femaleBtn;
        private System.Windows.Forms.Label dateofmonth;
        private System.Windows.Forms.Label day;
        private System.Windows.Forms.Label month;
        private System.Windows.Forms.Label year;
        private System.Windows.Forms.ComboBox dayComboBox;
        private System.Windows.Forms.ComboBox monthComboBox;
        private System.Windows.Forms.ComboBox yearComboBox;
        private System.Windows.Forms.Button registerButton;
    }
}

