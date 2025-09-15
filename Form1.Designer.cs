using System.Reflection.Metadata;

namespace Assignment1
{
    partial class frmWorkHours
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblHoursWorked = new Label();
            txtHoursWorked = new TextBox();
            btnSummarize = new Button();
            btnClear = new Button();
            lblSumResult = new Label();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(153, 34);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "&First Name";
            lblFirstName.Click += lblFirstName_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(153, 62);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(174, 31);
            txtFirstName.TabIndex = 1;
            txtFirstName.TextChanged += txtFirstName_TextChanged;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(472, 33);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "&Last Name";
            lblLastName.Click += label1_Click;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(472, 62);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(187, 31);
            txtLastName.TabIndex = 3;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(789, 38);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(127, 25);
            lblHoursWorked.TabIndex = 4;
            lblHoursWorked.Text = "&Hours Worked";
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(789, 62);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(186, 31);
            txtHoursWorked.TabIndex = 5;
            // 
            // btnSummarize
            // 
            btnSummarize.Location = new Point(158, 143);
            btnSummarize.Name = "btnSummarize";
            btnSummarize.Size = new Size(112, 34);
            btnSummarize.TabIndex = 7;
            btnSummarize.Text = "&Summarize";
            btnSummarize.UseVisualStyleBackColor = true;
            btnSummarize.Click += btnSummarize_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(327, 143);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 34);
            btnClear.TabIndex = 6;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.BorderStyle = BorderStyle.FixedSingle;
            lblSumResult.Location = new Point(158, 236);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(817, 92);
            lblSumResult.TabIndex = 8;
            lblSumResult.TextAlign = ContentAlignment.MiddleCenter;
            lblSumResult.Click += lblSumResult_Click;
            // 
            // frmWorkHours
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1155, 450);
            Controls.Add(lblSumResult);
            Controls.Add(btnClear);
            Controls.Add(btnSummarize);
            Controls.Add(txtHoursWorked);
            Controls.Add(lblHoursWorked);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmWorkHours";
            Text = "frmWorkHours";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblHoursWorked;
        private TextBox txtHoursWorked;
        private Button btnSummarize;
        private Button btnClear;
        private Label lblSumResult;
    }
}
