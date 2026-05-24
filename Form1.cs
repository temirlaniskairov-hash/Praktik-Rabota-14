using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR___14
{
    public partial class Form1 : Form
    {
        private object labelResult;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void MyDraw(Graphics g, int N, int r)
        {
            if (N == 0)
            {
                return; 
            }
            else
            {
                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;
                g.DrawEllipse(new Pen(Brushes.Blue, 2), centerX - r, centerY - r, r * 2, r * 2);
                MyDraw(g, N - 1, r + 20);
            }
        }

        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            MyDraw(g, 10, 20);
        }
    }
}