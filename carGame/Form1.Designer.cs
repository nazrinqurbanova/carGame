namespace carGame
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            car = new PictureBox();
            panel6 = new Panel();
            panel5 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            panel2 = new Panel();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            buttom = new PictureBox();
            left = new PictureBox();
            right = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)car).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)buttom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)left).BeginInit();
            ((System.ComponentModel.ISupportInitialize)right).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Controls.Add(car);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(454, 614);
            panel1.TabIndex = 0;
            // 
            // car
            // 
            car.Image = Properties.Resources.Taxi_Top_Yellow_26334;
            car.Location = new Point(287, 456);
            car.Name = "car";
            car.Size = new Size(125, 146);
            car.SizeMode = PictureBoxSizeMode.Zoom;
            car.TabIndex = 0;
            car.TabStop = false;
            car.Click += car_Click;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.Control;
            panel6.Location = new Point(210, 477);
            panel6.Name = "panel6";
            panel6.Size = new Size(33, 125);
            panel6.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.Control;
            panel5.Location = new Point(210, 324);
            panel5.Name = "panel5";
            panel5.Size = new Size(33, 125);
            panel5.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Control;
            panel4.Location = new Point(210, 165);
            panel4.Name = "panel4";
            panel4.Size = new Size(33, 125);
            panel4.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Location = new Point(210, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(33, 125);
            panel3.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonFace;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(buttom);
            panel2.Controls.Add(left);
            panel2.Controls.Add(right);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(452, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(328, 614);
            panel2.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 192, 0);
            button2.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(93, 215);
            button2.Name = "button2";
            button2.Size = new Size(150, 85);
            button2.TabIndex = 5;
            button2.Text = "Gas";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(93, 90);
            button1.Name = "button1";
            button1.Size = new Size(150, 85);
            button1.TabIndex = 4;
            button1.Text = "Break";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(142, 393);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 3;
            label1.Text = "Controls";
            // 
            // buttom
            // 
            buttom.Image = Properties.Resources.arrow_bottom_15598;
            buttom.Location = new Point(142, 495);
            buttom.Name = "buttom";
            buttom.Size = new Size(61, 107);
            buttom.SizeMode = PictureBoxSizeMode.Zoom;
            buttom.TabIndex = 2;
            buttom.TabStop = false;
            buttom.Click += buttom_Click;
            // 
            // left
            // 
            left.Image = Properties.Resources.arrow_left_15605;
            left.Location = new Point(39, 435);
            left.Name = "left";
            left.Size = new Size(125, 54);
            left.SizeMode = PictureBoxSizeMode.Zoom;
            left.TabIndex = 1;
            left.TabStop = false;
            left.Click += left_Click;
            // 
            // right
            // 
            right.Image = Properties.Resources.arrow_right_15604;
            right.Location = new Point(181, 435);
            right.Name = "right";
            right.Size = new Size(125, 57);
            right.SizeMode = PictureBoxSizeMode.Zoom;
            right.TabIndex = 0;
            right.TabStop = false;
            right.Click += right_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 614);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)car).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)buttom).EndInit();
            ((System.ComponentModel.ISupportInitialize)left).EndInit();
            ((System.ComponentModel.ISupportInitialize)right).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox buttom;
        private PictureBox left;
        private PictureBox right;
        private Button button2;
        private Button button1;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private PictureBox car;
        private System.Windows.Forms.Timer timer1;
    }
}
