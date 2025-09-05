using System.Reflection.Metadata;

namespace Assignment1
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblHoursWorked = new Label();
            txtHoursWorked = new TextBox();
            btnSummarize = new Button();
            btnClear = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(89, 34);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "&First Name";
            lblFirstName.Click += lblFirstName_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(89, 62);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(174, 31);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(393, 33);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "&Last Name";
            lblLastName.Click += label1_Click;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(393, 62);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(187, 31);
            txtLastName.TabIndex = 3;
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(725, 38);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(127, 25);
            lblHoursWorked.TabIndex = 4;
            lblHoursWorked.Text = "&Hours Worked";
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(725, 62);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(186, 31);
            txtHoursWorked.TabIndex = 5;
            // 
            // btnSummarize
            // 
            btnSummarize.Location = new Point(94, 143);
            btnSummarize.Name = "btnSummarize";
            btnSummarize.Size = new Size(112, 34);
            btnSummarize.TabIndex = 6;
            btnSummarize.Text = "&Summarize";
            btnSummarize.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(263, 143);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 34);
            btnClear.TabIndex = 7;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(316, 209);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 8;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1155, 450);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnSummarize);
            Controls.Add(txtHoursWorked);
            Controls.Add(lblHoursWorked);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Name = "Form1";
            Text = "Form1";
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
        private Label label1;
    }
}
