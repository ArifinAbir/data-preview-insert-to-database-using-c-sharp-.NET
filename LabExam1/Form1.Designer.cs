using System.Drawing;
using System.Windows.Forms;

namespace LabExam1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelCustomerName = new Label();
            labelCountry = new Label();
            labelGender = new Label();
            labelHobbies = new Label();
            labelStatus = new Label();
            txtCustomerName = new TextBox();
            cmbCountry = new ComboBox();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            chkReading = new CheckBox();
            chkPainting = new CheckBox();
            rbMarried = new RadioButton();
            rbUnmarried = new RadioButton();
            btnPreview = new Button();
            btnSubmit = new Button();
            panelGender = new Panel();
            panelStatus = new Panel();
            panelGender.SuspendLayout();
            panelStatus.SuspendLayout();
            SuspendLayout();
            // 
            // labelCustomerName
            // 
            labelCustomerName.AutoSize = true;
            labelCustomerName.Location = new Point(57, 36);
            labelCustomerName.Name = "labelCustomerName";
            labelCustomerName.Size = new Size(116, 20);
            labelCustomerName.TabIndex = 0;
            labelCustomerName.Text = "Customer Name";
            // 
            // labelCountry
            // 
            labelCountry.AutoSize = true;
            labelCountry.Location = new Point(57, 83);
            labelCountry.Name = "labelCountry";
            labelCountry.Size = new Size(60, 20);
            labelCountry.TabIndex = 1;
            labelCountry.Text = "Country";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(57, 133);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(57, 20);
            labelGender.TabIndex = 2;
            labelGender.Text = "Gender";
            // 
            // labelHobbies
            // 
            labelHobbies.AutoSize = true;
            labelHobbies.Location = new Point(57, 188);
            labelHobbies.Name = "labelHobbies";
            labelHobbies.Size = new Size(65, 20);
            labelHobbies.TabIndex = 3;
            labelHobbies.Text = "Hobbies";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(57, 233);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(49, 20);
            labelStatus.TabIndex = 4;
            labelStatus.Text = "Status";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(200, 33);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(200, 27);
            txtCustomerName.TabIndex = 5;
            // 
            // cmbCountry
            // 
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Items.AddRange(new object[] { "Bangladesh", "Australia", "USA","England","Denmark" });
            cmbCountry.Location = new Point(200, 80);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(200, 28);
            cmbCountry.TabIndex = 6;
            cmbCountry.SelectedIndex = 0;
            // 
            // panelGender
            // 
            panelGender.Controls.Add(rbMale);
            panelGender.Controls.Add(rbFemale);
            panelGender.Location = new Point(200, 125);
            panelGender.Name = "panelGender";
            panelGender.Size = new Size(200, 40);
            panelGender.TabIndex = 7;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Location = new Point(0, 8);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(63, 24);
            rbMale.TabIndex = 0;
            rbMale.TabStop = true;
            rbMale.Text = "Male";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(80, 8);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(78, 24);
            rbFemale.TabIndex = 1;
            rbFemale.TabStop = true;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // chkReading
            // 
            chkReading.AutoSize = true;
            chkReading.Location = new Point(200, 187);
            chkReading.Name = "chkReading";
            chkReading.Size = new Size(86, 24);
            chkReading.TabIndex = 8;
            chkReading.Text = "Reading";
            chkReading.UseVisualStyleBackColor = true;
            // 
            // chkPainting
            // 
            chkPainting.AutoSize = true;
            chkPainting.Location = new Point(300, 187);
            chkPainting.Name = "chkPainting";
            chkPainting.Size = new Size(84, 24);
            chkPainting.TabIndex = 9;
            chkPainting.Text = "Painting";
            chkPainting.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            panelStatus.Controls.Add(rbMarried);
            panelStatus.Controls.Add(rbUnmarried);
            panelStatus.Location = new Point(200, 225);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(250, 40);
            panelStatus.TabIndex = 10;
            // 
            // rbMarried
            // 
            rbMarried.AutoSize = true;
            rbMarried.Location = new Point(0, 8);
            rbMarried.Name = "rbMarried";
            rbMarried.Size = new Size(82, 24);
            rbMarried.TabIndex = 0;
            rbMarried.TabStop = true;
            rbMarried.Text = "Married";
            rbMarried.UseVisualStyleBackColor = true;
            // 
            // rbUnmarried
            // 
            rbUnmarried.AutoSize = true;
            rbUnmarried.Location = new Point(100, 8);
            rbUnmarried.Name = "rbUnmarried";
            rbUnmarried.Size = new Size(100, 24);
            rbUnmarried.TabIndex = 1;
            rbUnmarried.TabStop = true;
            rbUnmarried.Text = "Unmarried";
            rbUnmarried.UseVisualStyleBackColor = true;
            // 
            // btnPreview
            // 
            btnPreview.Location = new Point(200, 290);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(94, 29);
            btnPreview.TabIndex = 11;
            btnPreview.Text = "Preview";
            btnPreview.UseVisualStyleBackColor = true;
            btnPreview.Click += btnPreview_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(320, 290);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 12;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(btnPreview);
            Controls.Add(panelStatus);
            Controls.Add(chkPainting);
            Controls.Add(chkReading);
            Controls.Add(panelGender);
            Controls.Add(cmbCountry);
            Controls.Add(txtCustomerName);
            Controls.Add(labelStatus);
            Controls.Add(labelHobbies);
            Controls.Add(labelGender);
            Controls.Add(labelCountry);
            Controls.Add(labelCustomerName);
            Name = "Form1";
            Text = "Customer Data Entry Screen";
            panelGender.ResumeLayout(false);
            panelGender.PerformLayout();
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCustomerName;
        private Label labelCountry;
        private Label labelGender;
        private Label labelHobbies;
        private Label labelStatus;
        private TextBox txtCustomerName;
        private ComboBox cmbCountry;
        private RadioButton rbMale;
        private RadioButton rbFemale;
        private CheckBox chkReading;
        private CheckBox chkPainting;
        private RadioButton rbMarried;
        private RadioButton rbUnmarried;
        private Button btnPreview;
        private Button btnSubmit;
        private Panel panelGender;
        private Panel panelStatus;
    }
}
