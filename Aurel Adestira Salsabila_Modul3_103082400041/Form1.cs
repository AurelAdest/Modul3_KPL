using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aurel_Adestira_Salsabila_Modul3_103082400041
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Shown += (s, e) => this.ActiveControl = null;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban Anda Salah";
            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban Anda Benar";
            button2.BackColor = Color.Blue;
            button2.ForeColor = Color.White;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban Anda Salah";
            button3.BackColor = Color.Red;
            button3.ForeColor = Color.White;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban Anda Salah";
            button4.BackColor = Color.Red;
            button4.ForeColor = Color.White;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }
    }
}
