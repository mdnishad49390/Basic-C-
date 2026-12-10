namespace WinFormsApp1
{
    partial class Form4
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
            textBoxUserName = new TextBox();
            textBoxLastName = new TextBox();
            textBoxFirstName = new TextBox();
            textBoxPassword = new TextBox();
            UserName = new Label();
            FirstName = new Label();
            LastName = new Label();
            Password = new Label();
            comboBoxGender = new ComboBox();
            dateTimePickerDOB = new DateTimePicker();
            textBoxPhone = new TextBox();
            ad = new TextBox();
            Address = new Label();
            Phone = new Label();
            Gender = new Label();
            Dob = new Label();
            Email = new Label();
            textBoxEmail = new TextBox();
            Registration = new Button();
            LoginPage_Click = new Button();
            Delete_Click = new Button();
            SuspendLayout();
            // 
            // textBoxUserName
            // 
            textBoxUserName.Location = new Point(122, 40);
            textBoxUserName.Margin = new Padding(3, 2, 3, 2);
            textBoxUserName.Name = "textBoxUserName";
            textBoxUserName.Size = new Size(110, 23);
            textBoxUserName.TabIndex = 0;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(122, 176);
            textBoxLastName.Margin = new Padding(3, 2, 3, 2);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(110, 23);
            textBoxLastName.TabIndex = 1;
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(122, 110);
            textBoxFirstName.Margin = new Padding(3, 2, 3, 2);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(110, 23);
            textBoxFirstName.TabIndex = 2;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(122, 232);
            textBoxPassword.Margin = new Padding(3, 2, 3, 2);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = 'X';
            textBoxPassword.Size = new Size(110, 23);
            textBoxPassword.TabIndex = 3;
            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UserName.Location = new Point(38, 42);
            UserName.Name = "UserName";
            UserName.Size = new Size(69, 15);
            UserName.TabIndex = 4;
            UserName.Text = "UserName";
            // 
            // FirstName
            // 
            FirstName.AutoSize = true;
            FirstName.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FirstName.Location = new Point(38, 110);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(68, 15);
            FirstName.TabIndex = 5;
            FirstName.Text = "FirstName";
            // 
            // LastName
            // 
            LastName.AutoSize = true;
            LastName.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LastName.Location = new Point(38, 178);
            LastName.Name = "LastName";
            LastName.Size = new Size(66, 15);
            LastName.TabIndex = 6;
            LastName.Text = "LastName";
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password.Location = new Point(38, 234);
            Password.Name = "Password";
            Password.Size = new Size(65, 15);
            Password.TabIndex = 7;
            Password.Text = "Password";
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(455, 172);
            comboBoxGender.Margin = new Padding(3, 2, 3, 2);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(219, 23);
            comboBoxGender.TabIndex = 8;
            comboBoxGender.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dateTimePickerDOB
            // 
            dateTimePickerDOB.Location = new Point(455, 229);
            dateTimePickerDOB.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerDOB.Name = "dateTimePickerDOB";
            dateTimePickerDOB.Size = new Size(219, 23);
            dateTimePickerDOB.TabIndex = 9;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(455, 110);
            textBoxPhone.Margin = new Padding(3, 2, 3, 2);
            textBoxPhone.MaxLength = 11;
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(219, 23);
            textBoxPhone.TabIndex = 10;
            textBoxPhone.TextChanged += textBox5_TextChanged;
            // 
            // ad
            // 
            ad.Location = new Point(455, 42);
            ad.Margin = new Padding(3, 2, 3, 2);
            ad.Name = "ad";
            ad.Size = new Size(219, 23);
            ad.TabIndex = 11;
            // 
            // Address
            // 
            Address.AutoSize = true;
            Address.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Address.Location = new Point(375, 45);
            Address.Name = "Address";
            Address.Size = new Size(56, 15);
            Address.TabIndex = 12;
            Address.Text = "Address";
            // 
            // Phone
            // 
            Phone.AutoSize = true;
            Phone.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Phone.Location = new Point(375, 116);
            Phone.Name = "Phone";
            Phone.Size = new Size(63, 15);
            Phone.TabIndex = 13;
            Phone.Text = "PhoneNo";
            // 
            // Gender
            // 
            Gender.AutoSize = true;
            Gender.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Gender.Location = new Point(375, 175);
            Gender.Name = "Gender";
            Gender.Size = new Size(51, 15);
            Gender.TabIndex = 15;
            Gender.Text = "Gender";
            Gender.Click += label2_Click;
            // 
            // Dob
            // 
            Dob.AutoSize = true;
            Dob.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Dob.Location = new Point(375, 232);
            Dob.Name = "Dob";
            Dob.Size = new Size(32, 15);
            Dob.TabIndex = 16;
            Dob.Text = "Dob";
            Dob.Click += label3_Click;
            // 
            // Email
            // 
            Email.AutoSize = true;
            Email.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Email.Location = new Point(135, 278);
            Email.Name = "Email";
            Email.Size = new Size(40, 15);
            Email.TabIndex = 17;
            Email.Text = "Email";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(203, 275);
            textBoxEmail.Margin = new Padding(3, 2, 3, 2);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(273, 23);
            textBoxEmail.TabIndex = 18;
            // 
            // Registration
            // 
            Registration.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Registration.Location = new Point(291, 307);
            Registration.Margin = new Padding(3, 2, 3, 2);
            Registration.Name = "Registration";
            Registration.Size = new Size(108, 22);
            Registration.TabIndex = 19;
            Registration.Text = "Registration";
            Registration.UseVisualStyleBackColor = true;
            Registration.Click += Registration_Click;
            // 
            // LoginPage_Click
            // 
            LoginPage_Click.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginPage_Click.Location = new Point(592, 307);
            LoginPage_Click.Margin = new Padding(3, 2, 3, 2);
            LoginPage_Click.Name = "LoginPage_Click";
            LoginPage_Click.Size = new Size(98, 22);
            LoginPage_Click.TabIndex = 20;
            LoginPage_Click.Text = "LoginPage";
            LoginPage_Click.UseVisualStyleBackColor = true;
            LoginPage_Click.Click += LoginPage_Click_Click;
            // 
            // Delete_Click
            // 
            Delete_Click.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delete_Click.Location = new Point(25, 307);
            Delete_Click.Margin = new Padding(3, 2, 3, 2);
            Delete_Click.Name = "Delete_Click";
            Delete_Click.Size = new Size(82, 22);
            Delete_Click.TabIndex = 21;
            Delete_Click.Text = "Delete";
            Delete_Click.UseVisualStyleBackColor = true;
            Delete_Click.Click += Delete_Click_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(Delete_Click);
            Controls.Add(LoginPage_Click);
            Controls.Add(Registration);
            Controls.Add(textBoxEmail);
            Controls.Add(Email);
            Controls.Add(Dob);
            Controls.Add(Gender);
            Controls.Add(Phone);
            Controls.Add(Address);
            Controls.Add(ad);
            Controls.Add(textBoxPhone);
            Controls.Add(dateTimePickerDOB);
            Controls.Add(comboBoxGender);
            Controls.Add(Password);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(UserName);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxFirstName);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxUserName);
            ForeColor = SystemColors.Highlight;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form4";
            Text = "Form4";
            TransparencyKey = Color.Red;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxUserName;
        private TextBox textBoxLastName;
        private TextBox textBoxFirstName;
        private TextBox textBoxPassword;
        private Label UserName;
        private Label FirstName;
        private Label LastName;
        private Label Password;
        private ComboBox comboBoxGender;
        private DateTimePicker dateTimePickerDOB;
        private TextBox textBoxPhone;
        private TextBox ad;
        private Label Address;
        private Label Phone;
        private Label label1;
        private Label Gender;
        private Label Dob;
        private Label Email;
        private TextBox textBoxEmail;
        private Button Registration;
        private Button LoginPage_Click;
        private Button Delete_Click;
    }
}