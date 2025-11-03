using System;
using System.Windows.Forms;

namespace carGame
{
    public partial class Form1 : Form
    {
        int speed = 0;         
        int carSpeed = 10;      

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 20; 
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (speed > 0)
                speed -= 5;
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            speed += 5;
        }
        private void left_Click(object sender, EventArgs e)
        {
            if (car.Left > 0)
                car.Left -= carSpeed;
        }

        private void right_Click(object sender, EventArgs e)
        {
            if (car.Right < panel1.Width)
                car.Left += carSpeed;
        }

        private void car_Click(object sender, EventArgs e)
        {
            
        }

        private void buttom_Click(object sender, EventArgs e)
        {
            speed = 0;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            MoveLine(panel3);
            MoveLine(panel4);
            MoveLine(panel5);
        }
        void MoveLine(Panel line)
        {
            line.Top += speed;

            if (line.Top >= panel1.Height)
            {
                line.Top = -line.Height;
            }
        }
    }
}
