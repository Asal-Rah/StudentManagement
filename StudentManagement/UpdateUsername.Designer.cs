namespace StudentManagement
{
    partial class UpdateUsername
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
            UpUsertextBox = new TextBox();
            Usernamelabel = new Label();
            UpdatePersonalInfoButton = new Button();
            SuspendLayout();
            // 
            // UpUsertextBox
            // 
            UpUsertextBox.Location = new Point(336, 116);
            UpUsertextBox.Multiline = true;
            UpUsertextBox.Name = "UpUsertextBox";
            UpUsertextBox.Size = new Size(197, 74);
            UpUsertextBox.TabIndex = 24;
            // 
            // Usernamelabel
            // 
            Usernamelabel.AutoSize = true;
            Usernamelabel.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Usernamelabel.Location = new Point(22, 134);
            Usernamelabel.Name = "Usernamelabel";
            Usernamelabel.Size = new Size(294, 39);
            Usernamelabel.TabIndex = 25;
            Usernamelabel.Text = " New UserName:";
            // 
            // UpdatePersonalInfoButton
            // 
            UpdatePersonalInfoButton.BackColor = Color.Pink;
            UpdatePersonalInfoButton.Font = new Font("Lucida Calligraphy", 13.8F);
            UpdatePersonalInfoButton.Location = new Point(336, 238);
            UpdatePersonalInfoButton.Name = "UpdatePersonalInfoButton";
            UpdatePersonalInfoButton.Size = new Size(193, 82);
            UpdatePersonalInfoButton.TabIndex = 26;
            UpdatePersonalInfoButton.Text = "Update";
            UpdatePersonalInfoButton.UseVisualStyleBackColor = false;
            UpdatePersonalInfoButton.Click += UpdatePersonalInfoButton_Click;
            // 
            // UpdateUsername
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(UpdatePersonalInfoButton);
            Controls.Add(Usernamelabel);
            Controls.Add(UpUsertextBox);
            Name = "UpdateUsername";
            Text = "UpdateUsername";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox UpUsertextBox;
        private Label Usernamelabel;
        private Button UpdatePersonalInfoButton;
    }
}