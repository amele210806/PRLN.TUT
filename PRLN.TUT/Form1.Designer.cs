namespace PRLN.TUT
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
            label1 = new Label();
            lblRides = new Label();
            lblCombo = new Label();
            label4 = new Label();
            label5 = new Label();
            txtShow = new TextBox();
            txtRides = new TextBox();
            txtCombo = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 67);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Show:";
            // 
            // lblRides
            // 
            lblRides.AutoSize = true;
            lblRides.Location = new Point(70, 130);
            lblRides.Name = "lblRides";
            lblRides.Size = new Size(38, 15);
            lblRides.TabIndex = 1;
            lblRides.Text = "Rides:";
            // 
            // lblCombo
            // 
            lblCombo.AutoSize = true;
            lblCombo.Location = new Point(61, 194);
            lblCombo.Name = "lblCombo";
            lblCombo.Size = new Size(50, 15);
            lblCombo.TabIndex = 2;
            lblCombo.Text = "Combo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 257);
            label4.Name = "label4";
            label4.Size = new Size(128, 15);
            label4.TabIndex = 3;
            label4.Text = "Amount due = R240,00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(70, 306);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 4;
            label5.Text = "Enjoy your day.";
            // 
            // txtShow
            // 
            txtShow.Location = new Point(115, 61);
            txtShow.Name = "txtShow";
            txtShow.Size = new Size(100, 23);
            txtShow.TabIndex = 5;
            // 
            // txtRides
            // 
            txtRides.Location = new Point(115, 130);
            txtRides.Name = "txtRides";
            txtRides.Size = new Size(100, 23);
            txtRides.TabIndex = 6;
            // 
            // txtCombo
            // 
            txtCombo.Location = new Point(115, 186);
            txtCombo.Name = "txtCombo";
            txtCombo.Size = new Size(100, 23);
            txtCombo.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(437, 117);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txtCombo);
            Controls.Add(txtRides);
            Controls.Add(txtShow);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblCombo);
            Controls.Add(lblRides);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblRides;
        private Label lblCombo;
        private Label label4;
        private Label label5;
        private TextBox txtShow;
        private TextBox txtRides;
        private TextBox txtCombo;
        private Button button1;
    }
}
