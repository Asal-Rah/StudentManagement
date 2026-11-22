namespace StudentManagement
{
    partial class UpdatePersonalInfo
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
            UpFirstTextbox = new TextBox();
            UpLasttextBox = new TextBox();
            UpPhonetextBox = new TextBox();
            UpCodetextBox = new TextBox();
            UpAgetextBox = new TextBox();
            UpdatePersonalInfoButton = new Button();
            Usernamelabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // UpFirstTextbox
            // 
            UpFirstTextbox.Location = new Point(279, 12);
            UpFirstTextbox.Multiline = true;
            UpFirstTextbox.Name = "UpFirstTextbox";
            UpFirstTextbox.Size = new Size(193, 63);
            UpFirstTextbox.TabIndex = 14;
            // 
            // UpLasttextBox
            // 
            UpLasttextBox.Location = new Point(279, 109);
            UpLasttextBox.Multiline = true;
            UpLasttextBox.Name = "UpLasttextBox";
            UpLasttextBox.Size = new Size(193, 63);
            UpLasttextBox.TabIndex = 15;
            // 
            // UpPhonetextBox
            // 
            UpPhonetextBox.Location = new Point(279, 195);
            UpPhonetextBox.Multiline = true;
            UpPhonetextBox.Name = "UpPhonetextBox";
            UpPhonetextBox.Size = new Size(193, 63);
            UpPhonetextBox.TabIndex = 16;
            // 
            // UpCodetextBox
            // 
            UpCodetextBox.Location = new Point(279, 281);
            UpCodetextBox.Multiline = true;
            UpCodetextBox.Name = "UpCodetextBox";
            UpCodetextBox.Size = new Size(193, 63);
            UpCodetextBox.TabIndex = 17;
            // 
            // UpAgetextBox
            // 
            UpAgetextBox.Location = new Point(279, 375);
            UpAgetextBox.Multiline = true;
            UpAgetextBox.Name = "UpAgetextBox";
            UpAgetextBox.Size = new Size(193, 63);
            UpAgetextBox.TabIndex = 18;
            // 
            // UpdatePersonalInfoButton
            // 
            UpdatePersonalInfoButton.BackColor = Color.Pink;
            UpdatePersonalInfoButton.Font = new Font("Lucida Calligraphy", 13.8F);
            UpdatePersonalInfoButton.Location = new Point(561, 160);
            UpdatePersonalInfoButton.Name = "UpdatePersonalInfoButton";
            UpdatePersonalInfoButton.Size = new Size(193, 137);
            UpdatePersonalInfoButton.TabIndex = 19;
            UpdatePersonalInfoButton.Text = "Update";
            UpdatePersonalInfoButton.UseVisualStyleBackColor = false;
            UpdatePersonalInfoButton.Click += UpdatePersonalInfoButton_Click;
            // 
            // Usernamelabel
            // 
            Usernamelabel.AutoSize = true;
            Usernamelabel.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Usernamelabel.Location = new Point(55, 27);
            Usernamelabel.Name = "Usernamelabel";
            Usernamelabel.Size = new Size(212, 39);
            Usernamelabel.TabIndex = 20;
            Usernamelabel.Text = "First Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(64, 109);
            label1.Name = "label1";
            label1.Size = new Size(201, 39);
            label1.TabIndex = 21;
            label1.Text = "Last Name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1, 207);
            label2.Name = "label2";
            label2.Size = new Size(266, 39);
            label2.TabIndex = 22;
            label2.Text = "Phone Number:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 293);
            label3.Name = "label3";
            label3.Size = new Size(253, 39);
            label3.TabIndex = 23;
            label3.Text = "National Code:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(177, 389);
            label4.Name = "label4";
            label4.Size = new Size(88, 39);
            label4.TabIndex = 24;
            label4.Text = "Age:";
            // 
            // UpdatePersonalInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Usernamelabel);
            Controls.Add(UpdatePersonalInfoButton);
            Controls.Add(UpAgetextBox);
            Controls.Add(UpCodetextBox);
            Controls.Add(UpPhonetextBox);
            Controls.Add(UpLasttextBox);
            Controls.Add(UpFirstTextbox);
            Name = "UpdatePersonalInfo";
            Text = "UpdatePersonalInfo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox UpFirstTextbox;
        private TextBox UpLasttextBox;
        private TextBox UpPhonetextBox;
        private TextBox UpCodetextBox;
        private TextBox UpAgetextBox;
        private Button UpdatePersonalInfoButton;
        private Label Usernamelabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}