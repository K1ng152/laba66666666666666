using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаб1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        class DDD
        {
            string text;

            public void setString(string text)
            {
                this.text = text;
            }

            public string getString()
            {
                return this.text;
            }

            // ТИП_ДОСТУПА ТИП_ВОЗВ_ЗНАЧ ИМЯ(АРГУМЕНТЫ) {}
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DDD dd = new DDD();
            dd.setString ("ByeByeNig");
            this.Text = dd.getString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DDD dd = new DDD();
            dd.setString("HiNig");
            this.Text = dd.getString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            DDD dd = new DDD();

            dd.setString("123");
            this.Text = dd.getString();
        }
    }
}
