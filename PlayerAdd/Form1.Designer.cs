namespace PlayerAdd
{
    partial class AddPlayer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPlayer));
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            Fnamebox = new TextBox();
            Snamebox = new TextBox();
            TeamIDbox = new TextBox();
            Passwordbox = new TextBox();
            Add = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Impact", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Ivory;
            label1.Location = new Point(70, 71);
            label1.Name = "label1";
            label1.Size = new Size(121, 29);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Impact", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Ivory;
            label2.Location = new Point(70, 273);
            label2.Name = "label2";
            label2.Size = new Size(151, 29);
            label2.TabIndex = 1;
            label2.Text = "Second Name:";
            label2.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Impact", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Ivory;
            label4.Location = new Point(70, 121);
            label4.Name = "label4";
            label4.Size = new Size(95, 29);
            label4.TabIndex = 3;
            label4.Text = "Team ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Impact", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Ivory;
            label5.Location = new Point(70, 172);
            label5.Name = "label5";
            label5.Size = new Size(112, 29);
            label5.TabIndex = 4;
            label5.Text = "Password:";
            // 
            // Fnamebox
            // 
            Fnamebox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Fnamebox.Location = new Point(242, 80);
            Fnamebox.Name = "Fnamebox";
            Fnamebox.Size = new Size(154, 23);
            Fnamebox.TabIndex = 5;
            Fnamebox.KeyDown += Fnamebox_KeyDown;
            // 
            // Snamebox
            // 
            Snamebox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Snamebox.Location = new Point(242, 282);
            Snamebox.Name = "Snamebox";
            Snamebox.Size = new Size(154, 23);
            Snamebox.TabIndex = 6;
            Snamebox.Visible = false;
            // 
            // TeamIDbox
            // 
            TeamIDbox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TeamIDbox.Location = new Point(242, 127);
            TeamIDbox.Name = "TeamIDbox";
            TeamIDbox.Size = new Size(154, 23);
            TeamIDbox.TabIndex = 8;
            TeamIDbox.KeyDown += TeamIDbox_KeyDown;
            // 
            // Passwordbox
            // 
            Passwordbox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Passwordbox.Location = new Point(242, 178);
            Passwordbox.Name = "Passwordbox";
            Passwordbox.Size = new Size(154, 23);
            Passwordbox.TabIndex = 9;
            // 
            // Add
            // 
            Add.BackColor = Color.Transparent;
            Add.BackgroundImageLayout = ImageLayout.None;
            Add.FlatAppearance.BorderColor = Color.Black;
            Add.FlatAppearance.BorderSize = 0;
            Add.FlatStyle = FlatStyle.Flat;
            Add.Font = new Font("Impact", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Add.ForeColor = Color.White;
            Add.Location = new Point(187, 364);
            Add.Name = "Add";
            Add.Size = new Size(196, 50);
            Add.TabIndex = 11;
            Add.Text = "Add Player";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // AddPlayer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.playeradd;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(569, 450);
            Controls.Add(Add);
            Controls.Add(Passwordbox);
            Controls.Add(TeamIDbox);
            Controls.Add(Snamebox);
            Controls.Add(Fnamebox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddPlayer";
            Text = "Add Player Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private TextBox Fnamebox;
        private TextBox Snamebox;
        private TextBox TeamIDbox;
        private TextBox Passwordbox;
        private Button Add;
    }
}
