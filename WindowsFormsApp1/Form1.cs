using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        int count;
        private void button1_Click(object sender, EventArgs e)
        {
            count++;

            switch (count)
            {
                case 0:
                    label1.Text = "Ты дебил дебил";
                    break;
                case 1:
                    label1.Text = "Ты дебил в квадрате";
                    break;
                case 2:
                    label1.Text = "Ты дебил в кубе";
                    break;
                case 3:
                    label1.Text = "ВСЁ ХВАТИТ";
                    break;
                case 4:
                    label1.Text = "Задолбал";
                    break;
                case 5:
                    label1.Text = "ТЫ УРОД";
                    break;
                case 30:
                    label1.Text = "ТЫ СУКИН СЫН";
                    break;
                default:
                
                    label1.Text = $" Ты нажал на кнопку: {count}";
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
