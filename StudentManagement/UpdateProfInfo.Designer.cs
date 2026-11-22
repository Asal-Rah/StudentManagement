namespace StudentManagement
{
    partial class UpdateProfInfo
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
            ProfUpFirstTextbox = new TextBox();
            ProfUpLasttextBox = new TextBox();
            ProfUpCodetextBox = new TextBox();
            ProfUpPhonetextBox = new TextBox();
            ProfUpAgetextBox = new TextBox();
            ProfUpCardtextBox = new TextBox();
            UpdateProfInfoButton = new Button();
            Usernamelabel = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // ProfUpFirstTextbox
            // 
            ProfUpFirstTextbox.Location = new Point(290, 12);
            ProfUpFirstTextbox.Multiline = true;
            ProfUpFirstTextbox.Name = "ProfUpFirstTextbox";
            ProfUpFirstTextbox.Size = new Size(193, 63);
            ProfUpFirstTextbox.TabIndex = 15;
            // 
            // ProfUpLasttextBox
            // 
            ProfUpLasttextBox.Location = new Point(290, 115);
            ProfUpLasttextBox.Multiline = true;
            ProfUpLasttextBox.Name = "ProfUpLasttextBox";
            ProfUpLasttextBox.Size = new Size(193, 63);
            ProfUpLasttextBox.TabIndex = 16;
            // 
            // ProfUpCodetextBox
            // 
            ProfUpCodetextBox.Location = new Point(768, 12);
            ProfUpCodetextBox.Multiline = true;
            ProfUpCodetextBox.Name = "ProfUpCodetextBox";
            ProfUpCodetextBox.Size = new Size(193, 63);
            ProfUpCodetextBox.TabIndex = 17;
            // 
            // ProfUpPhonetextBox
            // 
            ProfUpPhonetextBox.Location = new Point(290, 237);
            ProfUpPhonetextBox.Multiline = true;
            ProfUpPhonetextBox.Name = "ProfUpPhonetextBox";
            ProfUpPhonetextBox.Size = new Size(193, 63);
            ProfUpPhonetextBox.TabIndex = 18;
            // 
            // ProfUpAgetextBox
            // 
            ProfUpAgetextBox.Location = new Point(768, 104);
            ProfUpAgetextBox.Multiline = true;
            ProfUpAgetextBox.Name = "ProfUpAgetextBox";
            ProfUpAgetextBox.Size = new Size(193, 63);
            ProfUpAgetextBox.TabIndex = 19;
            // 
            // ProfUpCardtextBox
            // 
            ProfUpCardtextBox.Location = new Point(768, 226);
            ProfUpCardtextBox.Multiline = true;
            ProfUpCardtextBox.Name = "ProfUpCardtextBox";
            ProfUpCardtextBox.Size = new Size(193, 63);
            ProfUpCardtextBox.TabIndex = 20;
            // 
            // UpdateProfInfoButton
            // 
            UpdateProfInfoButton.BackColor = Color.Pink;
            UpdateProfInfoButton.Font = new Font("Lucida Calligraphy", 13.8F);
            UpdateProfInfoButton.Location = new Point(440, 345);
            UpdateProfInfoButton.Name = "UpdateProfInfoButton";
            UpdateProfInfoButton.Size = new Size(193, 68);
            UpdateProfInfoButton.TabIndex = 21;
            UpdateProfInfoButton.Text = "Update";
            UpdateProfInfoButton.UseVisualStyleBackColor = false;
            UpdateProfInfoButton.Click += UpdateProfInfoButton_Click;
            // 
            // Usernamelabel
            // 
            Usernamelabel.AutoSize = true;
            Usernamelabel.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Usernamelabel.Location = new Point(55, 26);
            Usernamelabel.Name = "Usernamelabel";
            Usernamelabel.Size = new Size(212, 39);
            Usernamelabel.TabIndex = 22;
            Usernamelabel.Text = "First Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 128);
            label1.Name = "label1";
            label1.Size = new Size(201, 39);
            label1.TabIndex = 23;
            label1.Text = "Last Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1, 250);
            label2.Name = "label2";
            label2.Size = new Size(266, 39);
            label2.TabIndex = 24;
            label2.Text = "Phone Number:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(504, 26);
            label3.Name = "label3";
            label3.Size = new Size(253, 39);
            label3.TabIndex = 25;
            label3.Text = "National Code:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(669, 115);
            label4.Name = "label4";
            label4.Size = new Size(88, 39);
            label4.TabIndex = 26;
            label4.Text = "Age:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Lucida Calligraphy", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(654, 237);
            label5.Name = "label5";
            label5.Size = new Size(103, 39);
            label5.TabIndex = 27;
            label5.Text = "Card:";
            // 
            // UpdateProfInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Usernamelabel);
            Controls.Add(UpdateProfInfoButton);
            Controls.Add(ProfUpCardtextBox);
            Controls.Add(ProfUpAgetextBox);
            Controls.Add(ProfUpPhonetextBox);
            Controls.Add(ProfUpCodetextBox);
            Controls.Add(ProfUpLasttextBox);
            Controls.Add(ProfUpFirstTextbox);
            Name = "UpdateProfInfo";
            Text = "UpdateProfInfo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ProfUpFirstTextbox;
        private TextBox ProfUpLasttextBox;
        private TextBox ProfUpCodetextBox;
        private TextBox ProfUpPhonetextBox;
        private TextBox ProfUpAgetextBox;
        private TextBox ProfUpCardtextBox;
        private Button UpdateProfInfoButton;
        private Label Usernamelabel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}